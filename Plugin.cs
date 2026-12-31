using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using DualSideDoorBreach.Patches;
using SPTushonka.Reflection.Patching;
using System;

namespace DualSideDoorBreach
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency("com.sptushonka.core", ">=5.0.0")]
    public class Plugin : BasePlugin
    {
        public const string PluginGuid = "com.maschine.DualSideDoorBreach";
        public const string PluginName = "maschine-DualSideDoorBreach";
        public const string PluginVersion = "3.0.0";

        public static new ManualLogSource Log;
        public static ConfigEntry<bool> Enabled;
        public static ConfigEntry<bool> AdjustOpenDirection;
        public static ConfigEntry<bool> AllowNonBreachableDoors;
        public static ConfigEntry<bool> RequireKeyForLockedBreach;
        public static ConfigEntry<bool> ConsumeKeyOnLockedBreach;
        public static ConfigEntry<int> WrongSideKicksNeeded;
        public static ConfigEntry<bool> AllowBreachWithoutKey;
        public static ConfigEntry<float> NoKeyBaseChance;
        public static ConfigEntry<float> NoKeyChanceIncrease;
        public static ConfigEntry<bool> SprintRam;
        public static ConfigEntry<bool> RamKeyLockedDoors;
        public static ConfigEntry<float> RamDamage;
        public static ConfigEntry<bool> RamImpactEffect;
        public static ConfigEntry<float> RamMinSpeed;
        public static ConfigEntry<float> RamReach;
        public static bool PatchesApplied { get; private set; }

        public override void Load()
        {
            Log = base.Log;

            Enabled = Config.Bind("General", "Enabled", true,
                Tagged("Enable Mod", 30,
                    "Allow breaching doors from both sides. Turning this off works at once; if the game was started with it off, turning it on needs a restart."));
            AdjustOpenDirection = Config.Bind("General", "AdjustOpenDirection", true,
                Tagged("Swing Away From Player", 20,
                    "Swing the door away from the breaching player instead of always using the default direction. In Fika co-op keep this the same on all machines, otherwise a breached door ends up open to different sides for different players."));
            AllowNonBreachableDoors = Config.Bind("General", "AllowNonBreachableDoors", true,
                Tagged("Allow Non-Breachable Doors", 10,
                    "Also allow breaching doors marked as non-breachable in the map data (CanInteractWithBreach / CanBeBreached)."));

            RequireKeyForLockedBreach = Config.Bind("Locked Doors", "RequireMatchingKey", true,
                Tagged("Require Matching Key", 20,
                    "Key-locked doors can only be breached when the matching key is in your inventory, unless Allow Breach Without Key is on."));
            ConsumeKeyOnLockedBreach = Config.Bind("Locked Doors", "ConsumeKeyOnBreach", true,
                Tagged("Consume Key On Breach", 10,
                    "Use up one charge of the matching key when breaching a locked door. Only applies while Require Matching Key is on and Allow Breach Without Key is off."));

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

            SprintRam = Config.Bind("Sprint Ram", "SprintRam", true,
                Tagged("Ram Doors By Sprinting", 50,
                    "Sprint into a closed door to ram it open without stopping for a kick. A door is only rammed where a single kick from the same spot is certain to open it. Key-locked doors also need Ram Key-Locked Doors."));
            RamKeyLockedDoors = Config.Bind("Sprint Ram", "RamKeyLockedDoors", false,
                Tagged("Ram Key-Locked Doors", 40,
                    "Also ram doors that are locked with a key. The settings under Locked Doors apply: with Require Matching Key you need the key, and with Consume Key On Breach a ram uses up a charge as a kick does. While Allow Breach Without Key is on these doors are not rammed, because every kick is a roll then. Off by default so that a sprint cannot spend a key charge by accident."));
            RamDamage = Config.Bind("Sprint Ram", "RamDamage", 10f,
                Tagged("Damage To Your Arm", 30,
                    "Damage your left arm takes from ramming a wooden door, with the game's usual chance of a fracture. A metal door doubles it, and a locked door doubles it again. 0 turns the damage off.",
                    new AcceptableValueRange<float>(0f, 50f)));
            RamImpactEffect = Config.Bind("Sprint Ram", "RamImpactEffect", true,
                Tagged("Impact Jolt And Daze", 20,
                    "Jolt the view and the hands on impact and leave you dazed for half a second."));
            RamMinSpeed = Config.Bind("Sprint Ram", "RamMinSpeed", 4.5f,
                Tagged("Minimum Speed (m/s)", 10,
                    "How fast you have to be moving for a ram. Lower it if a heavy loadout keeps you from ramming doors.",
                    new AcceptableValueRange<float>(2f, 8f)));
            RamReach = Config.Bind("Sprint Ram", "RamReach", 0.7f,
                Tagged("Reach (m)", 0,
                    "How far ahead of you a door is rammed. Too short and you run into the door before it gives way, too long and it opens before you get there.",
                    new AcceptableValueRange<float>(0.4f, 1.5f)));

            if (Enabled.Value)
                EnablePatches();
            AddComponent<PluginDriver>();

            Log.LogInfo($"{PluginName} v{PluginVersion} loaded.");
        }

        private static void EnablePatches()
        {
            PatchesApplied = true;

            int failed = 0;
            foreach (ModulePatch patch in new ModulePatch[]
            {
                new DoorIsBreachAnglePatch(),
                new DoorKickOpenVectorPatch(),
                new DoorKickOpenWithoutKickerPatch(),
                new DoorInitSmoothOpenPatch(),
                new GetDoorBreachActionPatch(),
                new MovementContextStartDoorBreakPatch(),
                new MovementStateExecuteDoorInteractionPatch(),
            })
            {
                if (!TryEnable(patch))
                    failed++;
            }
            if (!TryEnable(new GamePlayerOwnerInteractionsChangedPatch()))
                failed += 3;
            else if (!TryEnable(new PlayerInteractionRaycastPatch()))
                failed += 2;
            else if (!TryEnable(new PlayerUpdateInteractionCachePatch()))
                failed++;

            if (failed > 0)
            {
                Log.LogError($"{failed} of 10 patches could not be applied, see the errors above. " +
                    "Breaching will not behave as described.");
            }
        }

        private static bool TryEnable(ModulePatch patch)
        {
            try
            {
                patch.Enable();
                return true;
            }
            catch (Exception)
            {
                try
                {
                    patch.Disable();
                }
                catch (Exception)
                {
                }

                return false;
            }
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
