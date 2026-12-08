using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SmartHouse
{
    // Camera-forward raycast that finds an IInteractable (light switch, lift button) within range and uses it on E.
    public class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] Transform rayOrigin;
        [SerializeField] float interactRange = 2.5f;
        [SerializeField] LayerMask interactMask = ~0;
        [SerializeField] GameObject promptRoot;
        [SerializeField] TMP_Text promptLabel;
        [SerializeField] TMP_Text feedbackLabel;
        [SerializeField] float feedbackDuration = 2f;

        public IInteractable CurrentTarget { get; private set; }
        public string LastFeedback { get; private set; } = "";

        float feedbackHideTime;

        void Start()
        {
            if (rayOrigin == null && Camera.main != null) rayOrigin = Camera.main.transform;
            SetPrompt(null);
            if (feedbackLabel != null) feedbackLabel.gameObject.SetActive(false);
        }

        void Update()
        {
            UpdateTarget();

            var kb = Keyboard.current;
            if (kb != null && kb.eKey.wasPressedThisFrame) TryInteract();

            if (feedbackLabel != null && feedbackLabel.gameObject.activeSelf && Time.time >= feedbackHideTime)
                feedbackLabel.gameObject.SetActive(false);
        }

        public void UpdateTarget()
        {
            IInteractable found = null;
            if (rayOrigin != null &&
                Physics.Raycast(rayOrigin.position, rayOrigin.forward, out var hit, interactRange, interactMask, QueryTriggerInteraction.Ignore))
                found = hit.collider.GetComponentInParent<IInteractable>();

            if (found != CurrentTarget)
            {
                CurrentTarget = found;
                SetPrompt(found);
            }
            else if (found != null && promptLabel != null && promptLabel.text != found.Prompt)
                promptLabel.text = found.Prompt; // lift prompts change with its state
        }

        // Returns true when something usable was in view and in range.
        public bool TryInteract()
        {
            if (CurrentTarget == null) return false;
            string msg = CurrentTarget.Interact();
            if (!string.IsNullOrEmpty(msg))
            {
                LastFeedback = msg;
                if (feedbackLabel != null)
                {
                    feedbackLabel.text = msg;
                    feedbackLabel.gameObject.SetActive(true);
                    feedbackHideTime = Time.time + feedbackDuration;
                }
            }
            return true;
        }

        void SetPrompt(IInteractable target)
        {
            if (promptRoot != null) promptRoot.SetActive(target != null);
            if (target != null && promptLabel != null) promptLabel.text = target.Prompt;
        }
    }
}
