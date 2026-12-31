using EFT;
using EFT.Interactive;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System;
using System.Reflection;
using UnityEngine;

namespace DualSideDoorBreach.Patches
{
    internal sealed class DoorIsBreachAnglePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(Door), nameof(Door.IsBreachAngle), new[] { typeof(Vector3) });
        }

        [PatchPrefix]
        private static bool Prefix(Door __instance, ref bool __result)
        {
            try
            {
                if (!Plugin.Enabled.Value)
                    return true;

                EDoorState state = DoorBreachUtil.RealState(__instance);
                if (!DoorBreachUtil.IsBreachAllowed(__instance, state))
                {
                    __result = false;
                    return false;
                }

                if (DoorBreachUtil.IsBreachOnlyInteractionDoor(__instance, state))
                    return true;

                __result = true;
                return false;
            }
            catch (Exception ex)
            {
                PatchGuard.Report(nameof(DoorIsBreachAnglePatch), ex);
                return true;
            }
        }
    }
    internal sealed class DoorKickOpenVectorPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(Door), nameof(Door.KickOpen), new[] { typeof(Vector3), typeof(bool) });
        }

        [PatchPrefix]
        private static void Prefix(Door __instance, Vector3 yourPosition)
        {
            try
            {
                if (!Plugin.Enabled.Value)
                    return;
                bool startedByBot = BreachAttemptService.TakeStartedByBot(__instance);

                if (Plugin.AdjustOpenDirection.Value && !startedByBot)
                {
                    if (!BreachKickContext.WithoutKicker)
                        BreachKickContext.Begin(__instance, yourPosition);
                    else if (BreachKickContext.TryGetRammer(__instance, out Vector3 rammer))
                        BreachKickContext.Begin(__instance, rammer);
                }
                if (PendingKeyConsume.TryTake(__instance, out Player breacher))
                    DoorKeyUtil.ConsumeKeyForBreach(__instance, breacher);
            }
            catch (Exception ex)
            {
                PatchGuard.Report(nameof(DoorKickOpenVectorPatch), ex);
            }
        }

        [PatchPostfix]
        private static void Postfix()
        {
            BreachKickContext.End();
        }

        [PatchFinalizer]
        private static Exception Finalizer(Exception __exception)
        {
            BreachKickContext.End();
            return __exception;
        }
    }
    internal sealed class DoorKickOpenWithoutKickerPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(Door), nameof(Door.KickOpen), new[] { typeof(bool) });
        }

        [PatchPrefix]
        private static void Prefix()
        {
            BreachKickContext.WithoutKicker = true;
        }

        [PatchPostfix]
        private static void Postfix()
        {
            BreachKickContext.WithoutKicker = false;
        }

        [PatchFinalizer]
        private static Exception Finalizer(Exception __exception)
        {
            BreachKickContext.WithoutKicker = false;
            return __exception;
        }
    }
    internal sealed class DoorInitSmoothOpenPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(
                typeof(WorldInteractiveObject.InteractionState),
                nameof(WorldInteractiveObject.InteractionState.InitSmoothOpen),
                new[]
                {
                    typeof(EDoorState),
                    typeof(float),
                    typeof(float),
                    typeof(AnimationCurve),
                    typeof(bool)
                });
        }

        [PatchPrefix]
        private static void Prefix(EDoorState state, ref float resultAngle)
        {
            if (state != EDoorState.Breaching)
                return;
            BreachKickContext.NoteKickSwing();
            if (!BreachKickContext.Active || !BreachKickContext.ReverseDirection)
                return;
            resultAngle = -resultAngle;
        }
    }
}
