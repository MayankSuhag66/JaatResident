using System;
using UnityEngine;

namespace SmartHouse
{
    // Moves a lift car between floors, opens/closes each floor's shaft door, and carries the player.
    public class LiftController : MonoBehaviour
    {
        enum State { Idle, Closing, Moving, Opening }

        [Serializable]
        public struct DoorPanel
        {
            public Transform panel;
            public int floor;
            public Vector3 openOffset; // local offset when fully open
        }

        [SerializeField] Transform car;                 // pivot = top of the car floor
        [SerializeField] float[] floorHeights = { 0f, 3.2f };
        [SerializeField] string[] floorNames = { "Ground Floor", "First Floor" };
        [SerializeField] DoorPanel[] doorPanels;
        [SerializeField] float speed = 1.2f;
        [SerializeField] float doorSpeed = 1.5f;
        [SerializeField] Vector3 carHalfExtents = new Vector3(0.8f, 1.2f, 0.8f);
        [SerializeField] CharacterController passenger;

        State state = State.Idle;
        int targetFloor;
        Vector3[] doorClosed;

        public int CurrentFloor { get; private set; }
        public bool IsBusy => state != State.Idle;
        public int FloorCount => floorHeights.Length;
        public string FloorName(int f) => f >= 0 && f < floorNames.Length ? floorNames[f] : "Floor " + f;

        void Awake()
        {
            if (car == null || floorHeights.Length == 0) { enabled = false; return; }
            CurrentFloor = NearestFloor(car.position.y);
            var p = car.position; p.y = floorHeights[CurrentFloor]; car.position = p;

            doorClosed = new Vector3[doorPanels != null ? doorPanels.Length : 0];
            for (int i = 0; i < doorClosed.Length; i++)
            {
                var d = doorPanels[i];
                if (d.panel == null) continue;
                doorClosed[i] = d.panel.localPosition;
                if (d.floor == CurrentFloor) d.panel.localPosition = doorClosed[i] + d.openOffset;
            }
        }

        public bool IsDoorOpen(int floor)
        {
            bool any = false;
            for (int i = 0; i < doorClosed.Length; i++)
            {
                var d = doorPanels[i];
                if (d.panel == null || d.floor != floor) continue;
                any = true;
                if ((d.panel.localPosition - (doorClosed[i] + d.openOffset)).sqrMagnitude > 1e-4f) return false;
            }
            return any;
        }

        // Returns false when the lift is busy or already at that floor.
        public bool RequestFloor(int floor)
        {
            if (state != State.Idle || floor == CurrentFloor || floor < 0 || floor >= floorHeights.Length) return false;
            targetFloor = floor;
            state = State.Closing;
            return true;
        }

        void Update()
        {
            switch (state)
            {
                case State.Closing:
                    if (MoveDoor(CurrentFloor, false)) state = State.Moving;
                    break;
                case State.Moving:
                    MoveCar();
                    break;
                case State.Opening:
                    if (MoveDoor(CurrentFloor, true)) state = State.Idle;
                    break;
            }
        }

        void MoveCar()
        {
            float y = car.position.y, goal = floorHeights[targetFloor];
            float next = Mathf.MoveTowards(y, goal, speed * Time.deltaTime);
            var delta = new Vector3(0f, next - y, 0f);
            bool riding = IsPassengerInside();

            // Going up: lift the rider first so the floor never pushes into the capsule; going down: floor first.
            if (riding && delta.y > 0f) passenger.Move(delta);
            car.position += delta;
            if (riding && delta.y < 0f) passenger.Move(delta);

            if (Mathf.Approximately(next, goal))
            {
                CurrentFloor = targetFloor;
                state = State.Opening;
            }
        }

        // Steps every panel of a floor toward open/closed; true once all have arrived.
        bool MoveDoor(int floor, bool open)
        {
            bool done = true;
            for (int i = 0; i < doorClosed.Length; i++)
            {
                var d = doorPanels[i];
                if (d.panel == null || d.floor != floor) continue;
                var goal = doorClosed[i] + (open ? d.openOffset : Vector3.zero);
                d.panel.localPosition = Vector3.MoveTowards(d.panel.localPosition, goal, doorSpeed * Time.deltaTime);
                if ((d.panel.localPosition - goal).sqrMagnitude > 1e-6f) done = false;
            }
            return done;
        }

        public bool IsPassengerInside()
        {
            if (passenger == null) return false;
            Vector3 local = car.InverseTransformPoint(passenger.transform.position);
            return Mathf.Abs(local.x) < carHalfExtents.x && Mathf.Abs(local.z) < carHalfExtents.z &&
                   local.y > -0.3f && local.y < carHalfExtents.y;
        }

        int NearestFloor(float y)
        {
            int best = 0;
            for (int i = 1; i < floorHeights.Length; i++)
                if (Mathf.Abs(floorHeights[i] - y) < Mathf.Abs(floorHeights[best] - y)) best = i;
            return best;
        }
    }
}
