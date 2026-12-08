using UnityEngine;

namespace SmartHouse
{
    // Hinged door: sits on the hinge pivot and swings openAngle degrees around it with an eased animation.
    public class Door : MonoBehaviour, IInteractable
    {
        [SerializeField] float openAngle = 90f;
        [SerializeField] float duration = 0.7f;

        Quaternion closedRotation;
        float t;      // 0 closed .. 1 open
        bool open;

        public bool IsOpen => open;
        public bool IsMoving => !Mathf.Approximately(t, open ? 1f : 0f);
        public string Prompt => open ? "Press E to Close Door" : "Press E to Open Door";

        void Awake() => closedRotation = transform.localRotation;

        public string Interact()
        {
            SetOpen(!open);
            return null;
        }

        public void SetOpen(bool value, bool instant = false)
        {
            open = value;
            if (instant) { t = open ? 1f : 0f; Apply(); }
        }

        void Update()
        {
            float target = open ? 1f : 0f;
            if (Mathf.Approximately(t, target)) return;
            t = Mathf.MoveTowards(t, target, Time.deltaTime / duration);
            Apply();
        }

        void Apply() => transform.localRotation = closedRotation * Quaternion.Euler(0f, openAngle * Mathf.SmoothStep(0f, 1f, t), 0f);
    }
}
