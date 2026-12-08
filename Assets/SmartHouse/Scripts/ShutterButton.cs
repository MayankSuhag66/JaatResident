using TMPro;
using UnityEngine;

namespace SmartHouse
{
    // Wall button (inside or outside the garage) that opens / closes / reverses the roller shutter.
    public class ShutterButton : MonoBehaviour, IInteractable
    {
        [SerializeField] GarageShutter shutter;
        [SerializeField] TMP_Text label; // big "OPEN GARAGE" / "CLOSE GARAGE" text on the panel

        public string Prompt => shutter == null ? "Shutter unavailable"
            : shutter.TargetOpen ? "Press E to Close Garage Shutter" : "Press E to Open Garage Shutter";

        public string Interact()
        {
            if (shutter == null) return null;
            shutter.Toggle();
            return shutter.TargetOpen ? "Garage shutter opening" : "Garage shutter closing";
        }

        void Update()
        {
            if (label == null || shutter == null) return;
            string text = shutter.TargetOpen ? "CLOSE\nGARAGE" : "OPEN\nGARAGE";
            if (label.text != text) label.text = text;
        }
    }
}
