using System;
using UnityEngine;

namespace SmartHouse
{
    // Owns one room's lighting: one or more real Light components plus their bulb visuals, switched together.
    public class RoomLightController : MonoBehaviour
    {
        [SerializeField] string displayName = "Room";
        [SerializeField] Light[] roomLights;
        [SerializeField] Renderer[] bulbRenderers;
        [SerializeField] Material bulbOnMaterial;
        [SerializeField] Material bulbOffMaterial;
        [SerializeField] bool startOn = true;

        public event Action<RoomLightController> StateChanged;

        public string DisplayName => displayName;
        public bool IsOn { get; private set; }

        void Awake() => Apply(startOn);

        public void Toggle() => SetOn(!IsOn);

        public void SetOn(bool on)
        {
            Apply(on);
            StateChanged?.Invoke(this);
        }

        void Apply(bool on)
        {
            IsOn = on;
            if (roomLights != null)
                foreach (var l in roomLights) if (l != null) l.enabled = on;
            var mat = on ? bulbOnMaterial : bulbOffMaterial;
            if (bulbRenderers != null && mat != null)
                foreach (var r in bulbRenderers) if (r != null) r.sharedMaterial = mat;
        }
    }
}
