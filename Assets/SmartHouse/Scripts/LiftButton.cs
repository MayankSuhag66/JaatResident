using UnityEngine;

namespace SmartHouse
{
    // A lift button: either a call button on a landing (callFloor >= 0) or the panel inside the car (callFloor < 0).
    public class LiftButton : MonoBehaviour, IInteractable
    {
        [SerializeField] LiftController lift;
        [SerializeField] int callFloor = -1;

        public string Prompt
        {
            get
            {
                if (lift == null) return "Lift unavailable";
                if (lift.IsBusy) return "Lift is moving...";
                if (callFloor < 0) return $"Press E to go to {lift.FloorName(NextFloor)}";
                return lift.CurrentFloor == callFloor ? "Lift is here" : "Press E to Call Lift";
            }
        }

        int NextFloor => (lift.CurrentFloor + 1) % lift.FloorCount;

        public string Interact()
        {
            if (lift == null || lift.IsBusy) return null;
            int floor = callFloor < 0 ? NextFloor : callFloor;
            return lift.RequestFloor(floor) ? $"Lift going to {lift.FloorName(floor)}" : null;
        }
    }
}
