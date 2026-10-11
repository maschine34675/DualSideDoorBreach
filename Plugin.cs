using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using DualSideDoorBreach.Patches;

namespace DualSideDoorBreach
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency(DoorDashCompat.PluginGuid, BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "com.maschine.DualSideDoorBreach";
        public const string PluginName = "maschine-DualSideDoorBreach";
        public const string PluginVersion = "2.0.2";

        public static ManualLogSource Log;
        public static ConfigEntry<bool> Enabled;
        public static ConfigEntry<bool> AdjustOpenDirection;
        public static ConfigEntry<bool> AllowNonBreachableDoors;
        public static ConfigEntry<bool> RequireKeyForLockedBreach;
        public static ConfigEntry<bool> ConsumeKeyOnLockedBreach;
        public static ConfigEntry<int> WrongSideKicksNeeded;
        public static ConfigEntry<bool> AllowBreachWithoutKey;
        public static ConfigEntry<float> NoKeyBaseChance;
        public static ConfigEntry<float> NoKeyChanceIncrease;
        public static ConfigEntry<bool> DoorDashCompatibility;

        private void Awake()
        {
            Log = Logger;

            Enabled = Config.Bind("General", "Enabled", true,
                Tagged("Enable Mod", 30, "Allow breaching doors from both sides."));
            AdjustOpenDirection = Config.Bind("General", "AdjustOpenDirection", true,
                Tagged("Swing Away From Player", 20,
                    "Swing the door away from the breaching player instead of always using the default direction."));
            AllowNonBreachableDoors = Config.Bind("General", "AllowNonBreachableDoors", true,
                Tagged("Allow Non-Breachable Doors", 10,
                    "Also allow breaching doors marked as non-breachable in the map data (CanInteractWithBreach / CanBeBreached)."));

            RequireKeyForLockedBreach = Config.Bind("Locked Doors", "RequireMatchingKey", true,
                Tagged("Require Matching Key", 20,
                    "Locked doors can only be breached when the matching key is in your inventory."));
            ConsumeKeyOnLockedBreach = Config.Bind("Locked Doors", "ConsumeKeyOnBreach", true,
                Tagged("Consume Key On Breach", 10,
                    "Use up one charge of the matching key when breaching a locked door."));

            WrongSideKicksNeeded = Config.Bind("Breach Attempts", "WrongSideKicksNeeded", 1,
                Tagged("Wrong-Side Kicks Needed", 30,
                    "Kicks needed to breach a door from the wrong side (against its swing direction). 1 = single kick, as before. In Fika co-op this value must match on all machines.",
                    new AcceptableValueRange<int>(1, 10)));
            AllowBreachWithoutKey = Config.Bind("Breach Attempts", "AllowBreachWithoutKey", false,
                Tagged("Allow Breach Without Key", 20,
                    "Key-locked doors can be breached without their key; every failed kick raises the chance of the next one. Keys are never consumed by breaching while this is enabled. Only applies while RequireMatchingKey is true. In Fika co-op this setting must match on all machines."));
            NoKeyBaseChance = Config.Bind("Breach Attempts", "NoKeyBaseChance", 0.2f,
                Tagged("Chance On First Kick", 10,
                    "Chance for the first kick to breach a key-locked door without the key.",
                    new AcceptableValueRange<float>(0f, 1f)));
            NoKeyChanceIncrease = Config.Bind("Breach Attempts", "NoKeyChanceIncrease", 0.2f,
                Tagged("Added Chance Per Failed Kick", 0,
                    "Added chance per failed kick on a key-locked door.",
                    new AcceptableValueRange<float>(0f, 1f)));

            DoorDashCompatibility = Config.Bind("Compatibility", "DoorDash", true,
                Tagged("DoorDash Compatibility", 0,
                    "Allow DoorDash sprint-ram breaching from both sides (requires the DoorDash mod)."));

            if (Enabled.Value)
            {
                new DoorIsBreachAnglePatch().Enable();
                new DoorBreachSuccessRollPatch().Enable();
                new DoorKickOpenVectorPatch().Enable();
                new DoorKickOpenBoolPatch().Enable();
                new DoorInitSmoothOpenPatch().Enable();
                new GetDoorBreachActionPatch().Enable();
                new DoorLockedBreachInteractPatch().Enable();
                new MovementContextLockedBreachPatch().Enable();
                new MovementContextBreachAttemptPatch().Enable();
                new PlayerInteractionRaycastPatch().Enable();
                DoorDashCompatPatcher.TryEnableAll();
            }

            Log.LogInfo($"{PluginName} v{PluginVersion} loaded.");
        }

        private static ConfigDescription Tagged(string displayName, int order, string description)
        {
            return Tagged(displayName, order, description, null);
        }

        private static ConfigDescription Tagged(string displayName, int order, string description,
            AcceptableValueBase acceptableValues)
        {
            return new ConfigDescription(
                description,
                acceptableValues,
                new ConfigurationManagerAttributes { DispName = displayName, Order = order });
        }
    }
}
