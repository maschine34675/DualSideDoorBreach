using Comfort.Common;
using EFT;
using EFT.Interactive;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DualSideDoorBreach
{
    internal static class BreachAttemptService
    {
        private static readonly Dictionary<IntPtr, int> Attempts = new Dictionary<IntPtr, int>();
        private static readonly HashSet<IntPtr> BotBreaches = new HashSet<IntPtr>();
        private static GameWorld _world;
        public static bool IsHumanBreacher(Player player)
        {
            if (player == null)
                return false;

            if (player.IsYourPlayer)
                return true;

            return player.Profile?.Info?.GroupId == "Fika";
        }

        public static bool RollAttempt(Door door, Player player, Vector3 interactionPosition, EDoorState state)
        {
            bool wrongSideGate = Plugin.WrongSideKicksNeeded.Value > 1
                && DoorBreachUtil.ShouldReverseBreachDirection(door, interactionPosition, state);

            bool noKeyGate = Plugin.AllowBreachWithoutKey.Value
                && Plugin.RequireKeyForLockedBreach.Value
                && state == EDoorState.Locked
                && !string.IsNullOrEmpty(door.KeyId);

            if (!wrongSideGate && !noKeyGate)
                return true;

            FollowWorld();
            IntPtr key = door.Pointer;
            Attempts.TryGetValue(key, out int count);
            count++;
            Attempts[key] = count;

            if (wrongSideGate && count < Plugin.WrongSideKicksNeeded.Value)
                return false;

            if (noKeyGate)
            {
                float chance = Mathf.Min(1f,
                    Plugin.NoKeyBaseChance.Value + Plugin.NoKeyChanceIncrease.Value * (count - 1));

                if (Hash01(door.Id, player.ProfileId, count) >= chance)
                    return false;
            }

            Attempts.Remove(key);
            return true;
        }
        public static void NoteBreachStart(Door door, bool human)
        {
            FollowWorld();
            if (human)
                BotBreaches.Remove(door.Pointer);
            else
                BotBreaches.Add(door.Pointer);
        }

        public static bool TakeStartedByBot(Door door)
        {
            return BotBreaches.Count > 0 && BotBreaches.Remove(door.Pointer);
        }
        public static void DropIfWorldGone()
        {
            FollowWorld();
        }

        private static void FollowWorld()
        {
            GameWorld world = CurrentWorld();
            if (GameRef.Same(_world, world))
                return;

            _world = world;
            Attempts.Clear();
            BotBreaches.Clear();
        }

        private static GameWorld CurrentWorld()
        {
            if (!Singleton<GameWorld>.Instantiated)
                return null;
            GameWorld world = Singleton<GameWorld>.Instance;
            return world != null ? world : null;
        }
        private static float Hash01(string doorId, string profileId, int attempt)
        {
            unchecked
            {
                uint hash = 2166136261u;
                hash = MixString(hash, doorId);
                hash = MixString(hash, profileId);
                hash = (hash ^ (uint)attempt) * 16777619u;
                return (hash & 0xFFFFFFu) / (float)0x1000000;
            }
        }

        private static uint MixString(uint hash, string value)
        {
            unchecked
            {
                if (value != null)
                {
                    foreach (char c in value)
                        hash = (hash ^ c) * 16777619u;
                }

                return (hash ^ 0x7Cu) * 16777619u;
            }
        }
    }
}
