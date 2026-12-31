using Comfort.Common;
using EFT;
using System;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;

namespace DualSideDoorBreach
{
    internal sealed class PluginDriver : MonoBehaviour
    {
        private const int HousekeepingInterval = 256;

        private int _frames;

        public PluginDriver(IntPtr pointer) : base(pointer)
        {
        }

        private void Update()
        {
            try
            {
                if (Plugin.Enabled?.Value == true)
                    PendingKeyConsume.Tick();
                else
                    PendingKeyConsume.Clear();

                SprintRam.Tick();

                if (++_frames >= HousekeepingInterval)
                {
                    _frames = 0;
                    BreachAttemptService.DropIfWorldGone();
                    if (!Singleton<GameWorld>.Instantiated)
                        OperatableFlip.Forget();
                }
            }
            catch (Exception ex)
            {
                Report(ex);
            }
        }

        private void OnDestroy()
        {
            SprintRam.Forget();
            PendingKeyConsume.Clear();
        }
        [HideFromIl2Cpp]
        private static void Report(Exception error)
        {
            PatchGuard.Report(nameof(PluginDriver), error);
        }
    }
}
