using EFT;
using EFT.Interactive;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System;
using System.Reflection;
using UnityEngine;

namespace DualSideDoorBreach.Patches
{
    internal sealed class MovementContextStartDoorBreakPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(MovementContext), nameof(MovementContext.StartDoorBreak));
        }

        [PatchPrefix]
        private static bool Prefix(MovementContext __instance, WorldInteractiveObject interactive)
        {
            try
            {
                if (!Plugin.Enabled.Value)
                    return true;

                Door door = interactive?.TryCast<Door>();
                if (door == null)
                    return true;
                Player player = __instance._player;
                if (player == null || !player.IsYourPlayer)
                    return true;

                return DoorKeyUtil.PlayerCanBreachLockedDoor(door, player);
            }
            catch (Exception ex)
            {
                PatchGuard.Report(nameof(MovementContextStartDoorBreakPatch) + ".Prefix", ex);
                return true;
            }
        }

        [PatchPostfix]
        private static void Postfix(MovementContext __instance, WorldInteractiveObject interactive, bool __runOriginal)
        {
            try
            {
                if (!__runOriginal || !Plugin.Enabled.Value)
                    return;

                Door door = interactive?.TryCast<Door>();
                if (door == null)
                    return;

                Player player = __instance._player;
                bool human = BreachAttemptService.IsHumanBreacher(player);
                BreachAttemptService.NoteBreachStart(door, human);
                if (!human)
                    return;
                EDoorState state = DoorBreachUtil.RealState(door);
                Vector3 from = __instance.InteractionParameters.InteractionPosition;

                bool opens = Decide(door, player, state, from);
                if (opens == __instance.NextBreachResult)
                    return;

                __instance.NextBreachResult = opens;
                __instance.PlayerAnimatorSetKickSucceed(opens);
            }
            catch (Exception ex)
            {
                PatchGuard.Report(nameof(MovementContextStartDoorBreakPatch) + ".Postfix", ex);
            }
        }

        private static bool Decide(Door door, Player player, EDoorState state, Vector3 from)
        {
            if (!DoorBreachUtil.IsBreachAllowed(door, state))
                return false;
            if (DoorBreachUtil.IsBreachOnlyInteractionDoor(door, state))
                return door.IsOnBreachSide(from);

            if (!BreachAttemptService.RollAttempt(door, player, from, state))
                return false;

            if (player.IsYourPlayer
                && !Plugin.AllowBreachWithoutKey.Value
                && DoorKeyUtil.AppliesLockedKeyRule(door, state))
            {
                PendingKeyConsume.Set(door, player);
            }

            return true;
        }
    }
}
