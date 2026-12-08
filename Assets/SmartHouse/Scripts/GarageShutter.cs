using UnityEngine;

namespace SmartHouse
{
    // Roller shutter: slats slide up and disappear into the drum at the top of the opening, with motor + end-stop sounds.
    public class GarageShutter : MonoBehaviour
    {
        [SerializeField] Transform[] slats;          // any order; local y positions are the closed layout
        [SerializeField] float travel = 3.2f;        // local units the curtain rises when fully open
        [SerializeField] float drumY = 3.2f;         // slats above this local y are rolled up (hidden)
        [SerializeField] float duration = 4f;
        [SerializeField] BoxCollider blocker;        // blocks the opening for the part that is down
        [SerializeField] AudioSource motor;
        [SerializeField] AudioClip motorLoop;
        [SerializeField] AudioClip endClunk;
        [SerializeField] bool startOpen = true;

        float[] closedY;
        Renderer[] renderers;
        float openness, target;
        float bottomClosedY;

        public bool TargetOpen => target > 0.5f;
        public bool IsMoving => !Mathf.Approximately(openness, target);
        public float Openness => openness;

        void Awake()
        {
            int n = slats != null ? slats.Length : 0;
            closedY = new float[n];
            renderers = new Renderer[n];
            bottomClosedY = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                closedY[i] = slats[i].localPosition.y;
                renderers[i] = slats[i].GetComponent<Renderer>();
                bottomClosedY = Mathf.Min(bottomClosedY, closedY[i] - slats[i].localScale.y / 2f);
            }
            openness = target = startOpen ? 1f : 0f;
            Apply();
        }

        // Starts moving toward the opposite end; pressing again mid-travel reverses it.
        public void Toggle()
        {
            target = TargetOpen ? 0f : 1f;
            if (motor != null && motorLoop != null)
            {
                motor.clip = motorLoop; motor.loop = true;
                motor.pitch = TargetOpen ? 1f : 0.94f; // slightly lower going down, like a loaded motor
                if (!motor.isPlaying) motor.Play();
            }
        }

        void Update()
        {
            if (!IsMoving) return;
            openness = Mathf.MoveTowards(openness, target, Time.deltaTime / duration);
            Apply();
            if (!IsMoving && motor != null)
            {
                motor.Stop();
                if (endClunk != null) motor.PlayOneShot(endClunk);
            }
        }

        void Apply()
        {
            float lift = openness * travel;
            for (int i = 0; i < closedY.Length; i++)
            {
                var p = slats[i].localPosition;
                p.y = closedY[i] + lift;
                slats[i].localPosition = p;
                if (renderers[i] != null) renderers[i].enabled = p.y < drumY;
            }
            if (blocker != null)
            {
                float bottom = bottomClosedY + lift, height = drumY - bottom;
                blocker.enabled = height > 0.05f;
                blocker.center = new Vector3(blocker.center.x, bottom + height / 2f, blocker.center.z);
                blocker.size = new Vector3(blocker.size.x, Mathf.Max(height, 0.01f), blocker.size.z);
            }
        }
    }
}
