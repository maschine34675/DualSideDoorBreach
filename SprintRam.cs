using Comfort.Common;
using EFT;
using EFT.Animations;
using EFT.Ballistics;
using EFT.HealthSystem;
using EFT.Interactive;
using System;
using UnityEngine;

namespace DualSideDoorBreach
{
    internal static class SprintRam
    {
        private const int PlayerRefreshInterval = 32;
        private const float ProbeHeight = 1.4f;
        private const float ProbeSideOffset = 0.1f;

        private const float RefusedDoorPause = 0.25f;
        private const float PauseAfterRam = 0.5f;

        private const float JoltHands = 2f;
        private const float JoltCamera = 4f;
        private const float StunSeconds = 0.5f;
        private const float StunStrength = 0.5f;

        private static Player _player;
        private static Transform _body;
        private static int _framesUntilRefresh;
        private static int _doorMask;
        private static float _nextRamTime;
        private static IntPtr _refusedDoor;
        private static float _refusedUntil;
        public static void Tick()
        {
            if (!Plugin.SprintRam.Value || !Plugin.Enabled.Value || !Plugin.PatchesApplied
                || !Singleton<GameWorld>.Instantiated)
            {
                Forget();
                return;
            }

            if (--_framesUntilRefresh <= 0)
                Refresh();
            if (ReferenceEquals(_player, null) || !_player.IsSprintEnabled)
                return;

            float now = Time.time;
            if (Time.timeScale <= 0f || now < _nextRamTime)
                return;
            if (_body == null)
            {
                Forget();
                return;
            }

            Vector3 forward = _body.forward;
            Vector3 velocity = _player.Velocity;
            float minSpeed = Plugin.RamMinSpeed.Value;
            if (velocity.x * velocity.x + velocity.z * velocity.z < minSpeed * minSpeed
                || velocity.x * forward.x + velocity.z * forward.z <= 0f)
            {
                return;
            }

            if (_doorMask == 0)
                _doorMask = LayersMaskController.PlayerStaticDoorMask.value;

            Vector3 origin = _body.position + Vector3.up * ProbeHeight;
            Vector3 side = _body.right * ProbeSideOffset;
            float reach = Plugin.RamReach.Value;
            if (!Physics.Raycast(origin + side, forward, out RaycastHit hit, reach, _doorMask)
                && !Physics.Raycast(origin - side, forward, out hit, reach, _doorMask))
            {
                return;
            }

            Collider collider = hit.collider;
            Door door = collider != null ? collider.GetComponentInParent<Door>() : null;
            if (door == null)
                return;
            IntPtr address = door.Pointer;
            if (address == _refusedDoor && now < _refusedUntil)
                return;

            if (TryRam(door))
            {
                _nextRamTime = now + PauseAfterRam;
                return;
            }

            _refusedDoor = address;
            _refusedUntil = now + RefusedDoorPause;
        }

        public static void Forget()
        {
            _player = null;
            _body = null;
            _framesUntilRefresh = 0;
            _refusedDoor = IntPtr.Zero;
        }

        private static void Refresh()
        {
            _framesUntilRefresh = PlayerRefreshInterval;

            GameWorld world = Singleton<GameWorld>.Instance;
            Player main = world != null ? world.MainPlayer : null;
            if (main == null)
            {
                _player = null;
                _body = null;
                return;
            }

            if (GameRef.Same(main, _player))
                return;

            _player = main;
            _body = main.transform;
        }

        private static bool TryRam(Door door)
        {
            Player player = _player;
            GameWorld world = Singleton<GameWorld>.Instance;
            if (world == null || !GameRef.Same(world.MainPlayer, player))
            {
                _framesUntilRefresh = 0;
                return false;
            }

            IHealthController life = player.HealthController;
            if (life == null || !life.IsAlive)
                return false;

            EDoorState state = door.DoorState;
            if (!DoorBreachUtil.CanRam(door, player, _body.position, state))
                return false;
            bool spendsKey = !Plugin.AllowBreachWithoutKey.Value
                && DoorKeyUtil.AppliesLockedKeyRule(door, state)
                && !DoorBreachUtil.IsBreachOnlyInteractionDoor(door, state);
            float damage = ImpactDamage(door, state);
            BreachKickContext.ExpectRam();
            player.ExecuteInteraction(door, new InteractionResult(EInteractionType.Breach));
            if (!BreachKickContext.RamSwingStarted)
                return false;

            if (spendsKey)
                DoorKeyUtil.ConsumeKeyForBreach(door, player);

            ApplyImpact(player, damage);
            return true;
        }

        private static float ImpactDamage(Door door, EDoorState state)
        {
            float damage = Plugin.RamDamage.Value;
            if (damage <= 0f)
                return 0f;
            AudioClip sound = door.BreachSound;
            string name = sound != null ? sound.name : null;
            if (name != null
                && (name.IndexOf("metal", StringComparison.OrdinalIgnoreCase) >= 0
                    || name.IndexOf("grate", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                damage *= 2f;
            }

            if (state == EDoorState.Locked)
                damage *= 2f;
            return damage;
        }

        private static void ApplyImpact(Player player, float damage)
        {
            bool jolt = Plugin.RamImpactEffect.Value;
            if (jolt)
            {
                ProceduralWeaponAnimation animation = player.ProceduralWeaponAnimation;
                ForceEffector react = animation != null ? animation.ForceReact : null;
                if (react != null)
                    react.AddForce(1f, JoltHands, JoltCamera);
            }

            ActiveHealthController health = player.ActiveHealthController;
            if (health == null)
                return;

            if (damage > 0f)
            {
                var impact = new DamageInfo();
                impact.DamageType = EDamageType.Fall;
                health.ApplyDamage(EBodyPart.LeftArm, damage, impact);
            }

            if (jolt)
                health.DoContusion(StunSeconds, StunStrength);
        }
    }
}
