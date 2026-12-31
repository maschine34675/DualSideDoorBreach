using EFT;
using EFT.Interactive;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System;
using System.Reflection;

namespace DualSideDoorBreach.Patches
{
    internal sealed class MovementStateExecuteDoorInteractionPatch : ModulePatch
    {
        private static bool _ramming;

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(MovementState), nameof(MovementState.ExecuteDoorInteraction));
        }

        [PatchPrefix]
        private static bool Prefix(WorldInteractiveObject interactive, InteractionResult interactionResult, Player user)
        {
            try
            {
                _ramming = false;
                if (!Plugin.Enabled.Value
                    || interactionResult == null
                    || interactionResult.InteractionType != EInteractionType.Breach)
                {
                    return true;
                }

                Door door = interactive?.TryCast<Door>();
                if (door == null)
                    return true;
                if (door.DoorState == EDoorState.Open || DoorBreachUtil.IgnoresKick(door))
                    return false;
                if (user == null || !BreachAttemptService.IsHumanBreacher(user))
                    return true;
                BreachAttemptService.NoteBreachStart(door, true);

                _ramming = true;
                BreachKickContext.BeginRam(door, user.Position);
                return true;
            }
            catch (Exception ex)
            {
                PatchGuard.Report(nameof(MovementStateExecuteDoorInteractionPatch) + ".Prefix", ex);
                return true;
            }
        }

        [PatchPostfix]
        private static void Postfix(Player user)
        {
            try
            {
                BreachKickContext.EndRam();

                bool ramming = _ramming;
                _ramming = false;
                if (!ramming || user == null || !BreachKickContext.RamSwingStarted)
                    return;
                MovementContext movement = user.MovementContext;
                if (movement != null)
                    movement.OnBreach();
            }
            catch (Exception ex)
            {
                PatchGuard.Report(nameof(MovementStateExecuteDoorInteractionPatch) + ".Postfix", ex);
            }
        }

        [PatchFinalizer]
        private static Exception Finalizer(Exception __exception)
        {
            BreachKickContext.EndRam();
            _ramming = false;
            return __exception;
        }
    }
}
