using BepInEx.Bootstrap;
using SPT.Reflection.Patching;
using System;
using System.IO;
using System.Linq;
using System.Reflection;

namespace DualSideDoorBreach
{
    internal static class DoorDashCompat
    {
        public const string PluginGuid = "com.tarkin.doordash";

        public static bool IsInstalled => Chainloader.PluginInfos.ContainsKey(PluginGuid);
        public static string InstalledVersion
        {
            get
            {
                if (!Chainloader.PluginInfos.TryGetValue(PluginGuid, out var pluginInfo))
                    return "(not installed)";

                var file = string.IsNullOrEmpty(pluginInfo.Location) ? "unknown file" : Path.GetFileName(pluginInfo.Location);
                return $"{pluginInfo.Metadata.Version} ({file})";
            }
        }
        public static string Describe(MethodBase method)
        {
            var parameters = string.Join(", ", method.GetParameters().Select(p => p.Name));
            return $"DoorDash {InstalledVersion}, {(method.IsStatic ? "static" : "instance")} {method.Name}({parameters})";
        }
        public static void RemoveFailedPatch(ModulePatch patch)
        {
            try
            {
                patch.Disable();
            }
            catch (Exception)
            {
            }
        }

        public static Type RaycastBreacherType
        {
            get
            {
                if (!Chainloader.PluginInfos.TryGetValue(PluginGuid, out var pluginInfo))
                    return null;

                return pluginInfo.Instance?.GetType().Assembly
                    .GetType("tarkin.doordash.RaycastBreacher");
            }
        }
    }
}
