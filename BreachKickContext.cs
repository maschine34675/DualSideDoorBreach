using EFT.Interactive;
using UnityEngine;

namespace DualSideDoorBreach
{
    internal static class BreachKickContext
    {
        public static bool Active { get; private set; }
        public static bool ReverseDirection { get; private set; }
        public static bool WithoutKicker { get; set; }
        public static bool RamSwingStarted { get; private set; }

        private static Door _rammedDoor;
        private static Vector3 _rammerPosition;
        public static void BeginRam(Door door, Vector3 rammerPosition)
        {
            _rammedDoor = door;
            _rammerPosition = rammerPosition;
            RamSwingStarted = false;
        }
        public static void ExpectRam()
        {
            RamSwingStarted = false;
        }
        public static void NoteKickSwing()
        {
            if (!ReferenceEquals(_rammedDoor, null))
                RamSwingStarted = true;
        }

        public static void EndRam()
        {
            _rammedDoor = null;
        }

        public static bool TryGetRammer(Door door, out Vector3 position)
        {
            position = _rammerPosition;
            return !ReferenceEquals(_rammedDoor, null) && GameRef.Same(_rammedDoor, door);
        }

        public static void Begin(Door door, Vector3 kickerPosition)
        {
            ReverseDirection = DoorBreachUtil.ShouldReverseBreachDirection(
                door, kickerPosition, DoorBreachUtil.RealState(door));
            Active = true;
        }

        public static void End()
        {
            Active = false;
            ReverseDirection = false;
        }
    }
}
