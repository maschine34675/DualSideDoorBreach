using EFT.Interactive;
using HarmonyLib;
using SPT.Reflection.Patching;
using System;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace DualSideDoorBreach.Patches
{
    internal sealed class DoorDashSwingCheckPatch : ModulePatch
    {
        private const string TargetName = "WillDoorSwingTowardsPlayer";

        private static MethodBase _targetMethod;
        private static bool _isApplied;

        public static void TryEnable()
        {
            if (_isApplied || !Plugin.DoorDashCompatibility.Value)
                return;

            if (!DoorDashCompat.IsInstalled)
            {
                Plugin.Log.LogInfo("DoorDash compatibility is enabled but DoorDash is not installed.");
                return;
            }

            var breacherType = DoorDashCompat.RaycastBreacherType;
            if (breacherType == null)
            {
                Plugin.Log.LogWarning($"DoorDash {DoorDashCompat.InstalledVersion} is installed but its RaycastBreacher type was not found; sprint rams keep DoorDash's own one-side rule.");
                return;
            }

            _targetMethod = FindSwingCheck(breacherType);
            if (_targetMethod == null)
            {
                Plugin.Log.LogWarning($"DoorDash {DoorDashCompat.InstalledVersion}: no {TargetName}(Door, Vector3) check was found; sprint rams keep DoorDash's own one-side rule.");
                return;
            }

            var patch = new DoorDashSwingCheckPatch();
            try
            {
                patch.Enable();
            }
            catch (Exception ex)
            {
                DoorDashCompat.RemoveFailedPatch(patch);
                Plugin.Log.LogWarning($"DoorDash {DoorDashCompat.InstalledVersion}: could not patch {TargetName} ({ex.GetBaseException().Message}); sprint rams keep DoorDash's own one-side rule.");
                return;
            }

            _isApplied = true;
            Plugin.Log.LogInfo($"DoorDash compatibility patch applied ({DoorDashCompat.Describe(_targetMethod)}).");
        }
        private static MethodBase FindSwingCheck(Type breacherType)
        {
            for (var type = breacherType; type != null && type != typeof(object); type = type.BaseType)
            {
                var match = AccessTools.GetDeclaredMethods(type).FirstOrDefault(IsSwingCheck);
                if (match != null)
                    return match;
            }

            return null;
        }

        private static bool IsSwingCheck(MethodInfo method)
        {
            if (method.Name != TargetName || method.ReturnType != typeof(bool))
                return false;

            var parameters = method.GetParameters();
            return parameters.Length == 2
                && parameters[0].ParameterType == typeof(Door)
                && parameters[1].ParameterType == typeof(Vector3);
        }

        protected override MethodBase GetTargetMethod()
        {
            return _targetMethod;
        }
        [PatchPrefix]
        private static bool Prefix(Door __0, Vector3 __1, ref bool __result)
        {
            if (!Plugin.Enabled.Value || !Plugin.DoorDashCompatibility.Value)
                return true;

            if (DoorBreachUtil.IsBreachOnlyInteractionDoor(__0))
                return true;

            if (!DoorBreachUtil.EvaluateIsBreachAngle(__0, __1))
            {
                __result = true;
                return false;
            }

            __result = false;
            return false;
        }
    }
}
