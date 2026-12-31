using Comfort.Common;
using EFT;
using EFT.Interactive;
using UnityEngine;

namespace DualSideDoorBreach
{
    internal static class PendingKeyConsume
    {
        private const float ValidSeconds = 3f;

        private static Door _door;
        private static Player _player;
        private static GameWorld _world;
        private static AbstractGame _game;
        private static float _setTime;

        public static void Set(Door door, Player player)
        {
            Tick();
            if (door == null || !TryGetCurrentContext(player, out var world, out var game))
                return;

            _door = door;
            _player = player;
            _world = world;
            _game = game;
            _setTime = Time.realtimeSinceStartup;
        }

        public static bool TryTake(Door door, out Player player)
        {
            player = null;
            Tick();
            if (_door == null || !GameRef.Same(_door, door))
                return false;

            player = _player;
            Clear();
            return true;
        }
        public static void Tick()
        {
            if (ReferenceEquals(_player, null))
                return;

            if (!IsValid())
                Clear();
        }

        public static void Clear()
        {
            _door = null;
            _player = null;
            _world = null;
            _game = null;
            _setTime = 0f;
        }

        private static bool IsValid()
        {
            if (_door == null || !TryGetCurrentContext(_player, out var world, out var game)
                || !GameRef.Same(_world, world) || !GameRef.Same(_game, game))
                return false;

            float age = Time.realtimeSinceStartup - _setTime;
            if (age < 0f || age > ValidSeconds)
                return false;
            return GameRef.Same(_player.MovementContext?.InteractionInfo.WorldInteractiveObject, _door);
        }

        private static bool TryGetCurrentContext(Player player, out GameWorld world, out AbstractGame game)
        {
            world = Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance : null;
            game = Singleton<AbstractGame>.Instantiated ? Singleton<AbstractGame>.Instance : null;
            return player != null && player.IsYourPlayer && !player.IsAI
                && player.HealthController?.IsAlive == true
                && world != null && GameRef.Same(world.MainPlayer, player)
                && game != null && game.Status == GameStatus.Started;
        }
    }
}
