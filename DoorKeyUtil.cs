using Diz.LanguageExtensions;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using KeyList = Il2CppSystem.Collections.Generic.List<EFT.InventoryLogic.KeyComponent>;

namespace DualSideDoorBreach
{
    internal static class DoorKeyUtil
    {
        private static KeyList _keys;

        public static bool AppliesLockedKeyRule(Door door, EDoorState state)
        {
            return Plugin.RequireKeyForLockedBreach.Value
                && state == EDoorState.Locked
                && !string.IsNullOrEmpty(door.KeyId);
        }
        public static bool PlayerCanBreachLockedDoor(Door door, Player player)
        {
            if (!Plugin.RequireKeyForLockedBreach.Value)
                return true;
            if (Plugin.AllowBreachWithoutKey.Value)
                return true;

            if (door.DoorState != EDoorState.Locked)
                return true;
            if (string.IsNullOrEmpty(door.KeyId))
                return true;

            return HasKeyFor(door, player);
        }

        public static bool HasKeyFor(Door door, Player player)
        {
            return player != null
                && GetMatchingKey(player, door) != null
                && MeetsSkillRequirement(player, door);
        }
        public static void ConsumeKeyForBreach(Door door, Player player)
        {
            if (!Plugin.RequireKeyForLockedBreach.Value
                || !Plugin.ConsumeKeyOnLockedBreach.Value
                || player == null)
            {
                return;
            }

            KeyComponent key = GetMatchingKey(player, door);
            if (key == null || !MeetsSkillRequirement(player, door))
                return;

            InventoryController inventory = player.InventoryController;
            bool? spend = ResolveSpend(player, key);
            DiscardResult discarded = null;

            if (spend == true)
            {
                key.NumberOfUsages++;

                int limit = key.Template.MaximumNumberOfUsage;
                if (limit > 0 && key.NumberOfUsages >= limit)
                {
                    OperationResult<DiscardResult> discard = ItemManipulator.Discard(key.Item, inventory, false);
                    if (discard == null || discard._Error_k__BackingField != null)
                        return;

                    discarded = discard.Value;
                }
            }

            IItemOwner owner = inventory.Cast<IItemOwner>();
            var result = new UnlockResult(key, discarded, true, spend != false);
            result.RaiseEvents(owner, CommandStatus.Begin);
            result.RaiseEvents(owner, CommandStatus.Succeed);

            if (spend == false)
            {
                GamePlayerOwner playerOwner = player.GetComponent<GamePlayerOwner>();
                if (playerOwner != null)
                    InteractionContextHelper.TryShowTriggeredPerkNotification(playerOwner, result);
            }
        }

        private static bool? ResolveSpend(Player player, KeyComponent key)
        {
            PerkManager perks = player.Profile?.Perks;
            float chance = perks != null ? perks.GetKeyUsageConsumptionChance(key) : 1f;

            Il2CppSystem.Nullable<bool> roll = PerkRuntimeUtility.ResolveAuthoritativeProbability(chance);
            if (roll == null || !roll.hasValue)
                return null;

            return roll.value;
        }

        private static KeyComponent GetMatchingKey(Player player, Door door)
        {
            string keyId = door.KeyId;
            InventoryEquipment equipment = player.InventoryController?.Inventory?.Equipment;
            if (string.IsNullOrEmpty(keyId) || equipment == null)
                return null;
            _keys ??= new KeyList();
            _keys.Clear();
            equipment.GetItemComponentsInChildrenNonAlloc(_keys, false);

            KeyComponent match = null;
            for (int i = 0; i < _keys.Count; i++)
            {
                KeyComponent key = _keys[i];
                if (key?.Template?.KeyId == keyId)
                {
                    match = key;
                    break;
                }
            }

            _keys.Clear();
            return match;
        }

        private static bool MeetsSkillRequirement(Player player, Door door)
        {
            if (!door.HasSkillRequirement)
                return true;

            if (!player.Skills.TryGetSkill(door.SkillRequirement, out Skill skill) || skill == null)
                return false;

            return skill.Level >= door.SkillMinLevelRequirement;
        }
    }
}
