using System;

namespace DualSideDoorBreach.Patches
{
    internal static class DoorDashCompatPatcher
    {
        public static void TryEnableAll()
        {
            TryEnable(DoorDashSwingCheckPatch.TryEnable, nameof(DoorDashSwingCheckPatch));
            TryEnable(DoorDashLockedDoorPatch.TryEnable, nameof(DoorDashLockedDoorPatch));
        }

        private static void TryEnable(Action enable, string patchName)
        {
            try
            {
                enable();
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning($"DoorDash {DoorDashCompat.InstalledVersion}: {patchName} was not applied ({ex.GetBaseException().Message}).");
            }
        }
    }
}
