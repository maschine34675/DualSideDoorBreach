using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System;
using System.Reflection;

namespace DualSideDoorBreach.Patches
{
    internal sealed class PlayerInteractionRaycastPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(Player), nameof(Player.InteractionRaycast));
        }

        [PatchPrefix]
        private static void Prefix(Player __instance)
        {
            try
            {
                OperatableFlip.End();

                if (!Plugin.Enabled.Value)
                    return;

                OperatableFlip.Begin(__instance._cachedInteractable);
            }
            catch (Exception ex)
            {
                PatchGuard.Report(nameof(PlayerInteractionRaycastPatch) + ".Prefix", ex);
            }
        }

        [PatchPostfix]
        private static void Postfix()
        {
            End(nameof(PlayerInteractionRaycastPatch) + ".Postfix");
        }

        [PatchFinalizer]
        private static Exception Finalizer(Exception __exception)
        {
            End(nameof(PlayerInteractionRaycastPatch) + ".Finalizer");
            return __exception;
        }

        private static void End(string where)
        {
            try
            {
                OperatableFlip.End();
            }
            catch (Exception ex)
            {
                PatchGuard.Report(where, ex);
            }
        }

        internal static void Restore(string where)
        {
            try
            {
                OperatableFlip.Restore();
            }
            catch (Exception ex)
            {
                PatchGuard.Report(where, ex);
            }
        }
    }
    internal sealed class PlayerUpdateInteractionCachePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(Player), nameof(Player.UpdateInteractionCache));
        }

        [PatchPostfix]
        private static void Postfix(Player __instance)
        {
            try
            {
                if (OperatableFlip.Checking)
                    OperatableFlip.Retarget(__instance._cachedInteractable);
            }
            catch (Exception ex)
            {
                PatchGuard.Report(nameof(PlayerUpdateInteractionCachePatch), ex);
            }
        }
    }
    internal sealed class GamePlayerOwnerInteractionsChangedPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GamePlayerOwner), nameof(GamePlayerOwner.InteractionsChangedHandler));
        }

        [PatchPrefix]
        private static void Prefix()
        {
            PlayerInteractionRaycastPatch.Restore(nameof(GamePlayerOwnerInteractionsChangedPatch));
        }
    }
}
