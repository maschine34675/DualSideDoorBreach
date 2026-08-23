using EFT;
using EFT.Interactive;
using HarmonyLib;
using SPT.Reflection.Patching;
using System;
using System.Reflection;

namespace DualSideDoorBreach.Patches
{
    internal sealed class MovementContextBreachAttemptPatch : ModulePatch
    {
        private static readonly MethodInfo BreachStartMethod =
            AccessTools.Method(typeof(MovementContext), nameof(MovementContext.StartDoorBreak));

        private static readonly FieldInfo PlayerField =
            AccessTools.Field(typeof(MovementContext), "_player");

        protected override MethodBase GetTargetMethod()
        {
            return BreachStartMethod;
        }

        [PatchPrefix]
        private static void Prefix(MovementContext __instance)
        {
            if (!Plugin.Enabled.Value)
                return;

            var player = (Player)PlayerField.GetValue(__instance);
            BreachRollContext.Begin(BreachAttemptService.IsHumanBreacher(player));
        }

        [PatchPostfix]
        private static void Postfix(MovementContext __instance, WorldInteractiveObject interactive)
        {
            if (!Plugin.Enabled.Value)
                return;
            bool rollExecuted = BreachRollContext.RollExecuted;
            BreachRollContext.End();
            if (!rollExecuted)
                return;

            var door = interactive as Door;
            if (door == null || !__instance.NextBreachResult)
                return;

            var player = (Player)PlayerField.GetValue(__instance);
            if (!BreachAttemptService.IsHumanBreacher(player))
                return;
            var effectiveState = door.DoorState == EDoorState.Interacting
                ? door.FallbackState
                : door.DoorState;

            if (DoorBreachUtil.IsBreachOnlyInteractionDoor(door, effectiveState))
                return;

            if (BreachAttemptService.RollAttempt(door, player, __instance.InteractionParameters.InteractionPosition))
            {
                if (player.IsYourPlayer
                    && !Plugin.AllowBreachWithoutKey.Value
                    && DoorKeyUtil.AppliesLockedKeyRule(door))
                {
                    PendingKeyConsume.Set(door, player, boundToInteraction: true);
                }

                return;
            }

            __instance.NextBreachResult = false;
            __instance.PlayerAnimatorSetKickSucceed(false);
        }

        [PatchFinalizer]
        private static Exception Finalizer(Exception __exception)
        {
            BreachRollContext.End();
            return __exception;
        }
    }
}
