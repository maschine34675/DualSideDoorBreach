using EFT.Interactive;
using UnityEngine;

namespace DualSideDoorBreach
{
    internal static class OperatableFlip
    {
        private static GameObject _lookedAt;
        private static Door _lookedAtDoor;
        private static Door _flipped;
        private static bool _checking;

        public static bool Checking => _checking;
        public static void Begin(GameObject lookedAt)
        {
            Restore();
            _checking = true;
            Apply(lookedAt);
        }
        public static void Retarget(GameObject lookedAt)
        {
            if (!_checking || GameRef.Same(_lookedAt, lookedAt))
                return;

            Restore();
            Apply(lookedAt);
        }
        public static void End()
        {
            _checking = false;
            Restore();
        }

        private static void Apply(GameObject lookedAt)
        {
            if (!GameRef.Same(_lookedAt, lookedAt))
            {
                _lookedAt = lookedAt;
                _lookedAtDoor = FindDoor(lookedAt);
            }

            Door door = _lookedAtDoor;
            if (door == null || door.Operatable)
                return;

            if (!DoorBreachUtil.IsBreachOnlyInteractionDoor(door, DoorBreachUtil.RealState(door)))
                return;

            door.Operatable = true;
            _flipped = door;
        }

        public static void Restore()
        {
            Door door = _flipped;
            if (ReferenceEquals(door, null))
                return;

            _flipped = null;
            if (door != null)
                door.Operatable = false;
        }
        public static void Forget()
        {
            End();
            _lookedAt = null;
            _lookedAtDoor = null;
        }

        private static Door FindDoor(GameObject lookedAt)
        {
            if (lookedAt == null)
                return null;
            InteractableObject target = lookedAt.GetComponentInParent<InteractableObject>();
            if (target != null)
                return target.TryCast<Door>();
            InteractiveProxy proxy = lookedAt.GetComponent<InteractiveProxy>();
            WorldInteractiveObject linked = proxy != null ? proxy.Link : null;
            return linked != null ? linked.TryCast<Door>() : null;
        }
    }
}
