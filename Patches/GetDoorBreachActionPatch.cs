using EFT;
using EFT.Interactive;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System;
using System.Reflection;

namespace DualSideDoorBreach.Patches
{
    internal sealed class GetDoorBreachActionPatch : ModulePatch
    {
        private const string BreachActionName = "Breach";

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(
                typeof(InteractionContextHelper),
                nameof(InteractionContextHelper.GetAvailableActions),
                new[] { typeof(GamePlayerOwner), typeof(Door) });
        }

        [PatchPostfix]
        private static void Postfix(GamePlayerOwner owner, Door door, AvailableInteractionState __result)
        {
            try
            {
                if (!Plugin.Enabled.Value || __result == null || owner == null || door == null)
                    return;

                EDoorState state = door.DoorState;
                if (state != EDoorState.Shut && state != EDoorState.Locked)
                    return;

                var actions = __result.Actions;
                if (actions == null)
                    return;
                for (int i = 0; i < actions.Count; i++)
                {
                    InteractionAction action = actions[i];
                    if (action == null || action.Name != BreachActionName)
                        continue;

                    if (DoorBreachUtil.IsBreachOnlyInteractionDoor(door, state))
                    {
                        if (DoorKeyUtil.AppliesLockedKeyRule(door, state)
                            && !DoorKeyUtil.PlayerCanBreachLockedDoor(door, owner.Player))
                        {
                            action.Disabled = true;
                        }
                    }
                    else
                    {
                        action.Disabled = !DoorBreachUtil.IsBreachActionAvailable(owner, door, state);
                    }

                    break;
                }
            }
            catch (Exception ex)
            {
                PatchGuard.Report(nameof(GetDoorBreachActionPatch), ex);
            }
        }
    }
}
