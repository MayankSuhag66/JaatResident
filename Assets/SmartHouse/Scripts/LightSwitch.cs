using UnityEngine;

namespace SmartHouse
{
    // Wall switch bound to exactly one RoomLightController. Interact() is input-agnostic,
    // so a VR controller or AR tap can call it the same way the desktop raycast does.
    public class LightSwitch : MonoBehaviour, IInteractable
    {
        [SerializeField] RoomLightController target;
        [SerializeField] Renderer indicatorRenderer;
        [SerializeField] Material indicatorOnMaterial;
        [SerializeField] Material indicatorOffMaterial;
        [SerializeField] Transform rocker;
        [SerializeField] float rockerAngle = 15f;
        [SerializeField] string promptText = "Press E to Toggle Light";

        public RoomLightController Target => target;
        public string Prompt => promptText;

        void OnEnable()
        {
            if (target == null)
            {
                Debug.LogWarning($"{name}: no RoomLightController assigned.", this);
                return;
            }
            target.StateChanged += Refresh;
            Refresh(target);
        }

        void Start()
        {
            if (target != null) Refresh(target); // light's Awake may run after our OnEnable
        }

        void OnDisable()
        {
            if (target != null) target.StateChanged -= Refresh;
        }

        public string Interact()
        {
            if (target == null) return null;
            target.Toggle();
            return $"{target.DisplayName} Light: {(target.IsOn ? "ON" : "OFF")}";
        }

        void Refresh(RoomLightController light)
        {
            bool on = light.IsOn;
            if (indicatorRenderer != null)
            {
                var mat = on ? indicatorOnMaterial : indicatorOffMaterial;
                if (mat != null) indicatorRenderer.sharedMaterial = mat;
            }
            if (rocker != null) rocker.localRotation = Quaternion.Euler(on ? -rockerAngle : rockerAngle, 0f, 0f);
        }
    }
}
