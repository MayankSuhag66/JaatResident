using System.Text;
using TMPro;
using UnityEngine;

namespace SmartHouse
{
    // Lists every assigned light's real state; rebuilt only when a light changes.
    public class LightStatusPanel : MonoBehaviour
    {
        [SerializeField] RoomLightController[] lights;
        [SerializeField] TMP_Text label;

        readonly StringBuilder sb = new StringBuilder();

        void OnEnable()
        {
            foreach (var l in lights) if (l != null) l.StateChanged += OnChanged;
            Rebuild();
        }

        void OnDisable()
        {
            foreach (var l in lights) if (l != null) l.StateChanged -= OnChanged;
        }

        void Start() => Rebuild(); // lights apply their start state in Awake

        void OnChanged(RoomLightController _) => Rebuild();

        public string Text => label != null ? label.text : "";

        void Rebuild()
        {
            if (label == null) return;
            sb.Clear().Append("<b>LIGHT STATUS</b>");
            foreach (var l in lights)
            {
                if (l == null) continue;
                sb.Append('\n').Append(l.DisplayName).Append(": ")
                  .Append(l.IsOn ? "<color=#5CFF6A>ON</color>" : "<color=#FF5C5C>OFF</color>");
            }
            label.text = sb.ToString();
        }
    }
}
