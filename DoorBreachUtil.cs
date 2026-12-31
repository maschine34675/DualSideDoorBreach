using EFT;
using EFT.Interactive;
using UnityEngine;

namespace DualSideDoorBreach
{
    internal static class DoorBreachUtil
    {
        public static EDoorState RealState(Door door)
        {
            EDoorState state = door.DoorState;
            return state == EDoorState.Interacting ? door.FallbackState : state;
        }
        public static bool IsBreachOnlyInteractionDoor(Door door, EDoorState state)
        {
            if (door == null)
                return false;

            if (door.CanInteractWithBreach
                && state == EDoorState.Locked
                && string.IsNullOrEmpty(door.KeyId))
            {
                return true;
            }

            if (door.Operatable)
                return false;

            return door.CanInteractWithBreach || door.CanBeBreached;
        }

        public static bool IsBreachAllowed(Door door, EDoorState state)
        {
            if (Plugin.AllowNonBreachableDoors.Value)
                return door.CanInteractWithBreach || door.Operatable;

            if (IsBreachOnlyInteractionDoor(door, state))
                return true;

            if (!door.Operatable)
                return door.CanInteractWithBreach || door.CanBeBreached;

            return door.CanInteractWithBreach;
        }
        public static bool IsBreachActionAvailable(GamePlayerOwner owner, Door door, EDoorState state)
        {
            Player player = owner.Player;
            if (player == null || !IsBreachAllowed(door, state))
                return false;

            if (IsProneBreachBlocked(player.MovementContext.CurrentState.Name))
                return false;

            return DoorKeyUtil.PlayerCanBreachLockedDoor(door, player);
        }
        public static bool ShouldReverseBreachDirection(Door door, Vector3 kickerPosition, EDoorState state)
        {
            if (IsBreachOnlyInteractionDoor(door, state))
                return false;
            return !(door.Operatable && door.IsOnBreachSide(kickerPosition));
        }
        public static bool CanRam(Door door, Player player, Vector3 from, EDoorState state)
        {
            if (state != EDoorState.Shut && state != EDoorState.Locked)
                return false;
            if (door.NoInteractionsAllowed
                || door.specificInteractionContext != ESpecificInteractionContext.None
                || IsNotAHingedDoor(door)
                || !IsBreachAllowed(door, state)
                || IgnoresKick(door))
            {
                return false;
            }

            bool breachOnly = IsBreachOnlyInteractionDoor(door, state);
            if (state == EDoorState.Locked
                && !string.IsNullOrEmpty(door.KeyId)
                && !CanRamKeyLocked(door, player, breachOnly))
            {
                return false;
            }
            if (breachOnly)
                return door.CanInteractWithBreach && door.IsOnBreachSide(from) && door.IsBreachAngle(from);
            return !ShouldReverseBreachDirection(door, from, state)
                || (Plugin.AdjustOpenDirection.Value && Plugin.WrongSideKicksNeeded.Value <= 1);
        }

        private static bool CanRamKeyLocked(Door door, Player player, bool breachOnly)
        {
            if (!Plugin.RamKeyLockedDoors.Value)
                return false;
            if (!Plugin.RequireKeyForLockedBreach.Value)
                return true;
            if (Plugin.AllowBreachWithoutKey.Value)
                return breachOnly || Plugin.NoKeyBaseChance.Value >= 1f;

            return DoorKeyUtil.HasKeyFor(door, player);
        }
        public static bool IgnoresKick(Door door)
        {
            if (door._waitingServerMotionStart)
                return true;

            WorldInteractiveObject.InteractionState motion = door._interaction;
            return motion != null && motion.ResultState == EDoorState.Breaching && !motion.Break;
        }
        private static bool IsNotAHingedDoor(Door door)
        {
            return door.TryCast<KeycardDoor>() != null
                || door.TryCast<SlidingDoor>() != null
                || door.TryCast<DoorSwitch>() != null;
        }

        public static bool IsProneBreachBlocked(EPlayerState playerState)
        {
            return playerState == EPlayerState.ProneIdle
                || playerState == EPlayerState.ProneMove
                || playerState == EPlayerState.Prone2Stand;
        }
    }
}
