using System;
using System.Collections.Generic;

namespace DualSideDoorBreach
{
    internal static class PatchGuard
    {
        private static readonly HashSet<string> Reported = new HashSet<string>();

        public static void Report(string where, Exception error)
        {
            if (!Reported.Add(where))
                return;

            Plugin.Log.LogError($"{where} failed, further failures there are not logged: {error}");
        }
    }
}
