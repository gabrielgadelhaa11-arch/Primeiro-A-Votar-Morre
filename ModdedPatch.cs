using System;
using HarmonyLib;

namespace PrimeiroAVotarMorre.Patches
{
    internal static class ModdedPatch
    {
        internal static void Aplicar(Harmony harmony)
        {
            try
            {
                harmony.Patch(
                    AccessTools.Method(typeof(Constants), "GetBroadcastVersion"),
                    postfix: new HarmonyMethod(typeof(ModdedPatch), nameof(VersionPostfix)));
                harmony.Patch(
                    AccessTools.Method(typeof(Constants), "IsVersionModded"),
                    prefix: new HarmonyMethod(typeof(ModdedPatch), nameof(ModdedPrefix)));
            }
            catch (Exception e)
            {
                Plugin.Logger.LogError("Falha ao marcar como modded: " + e);
            }
        }

        private static bool ServidorOficial()
        {
            var sm = ServerManager.Instance;
            if (sm == null || sm.CurrentRegion == null) return false;

            string nome = sm.CurrentRegion.Name;
            return nome == "North America" || nome == "Europe" || nome == "Asia";
        }

        public static void VersionPostfix(ref int __result)
        {
            var client = AmongUsClient.Instance;
            if (client != null && client.NetworkMode != NetworkModes.OnlineGame) return;
            if (!ServidorOficial()) return;
            if (__result % 50 < 25) __result += 25;
        }

        public static bool ModdedPrefix(ref bool __result)
        {
            if (!ServidorOficial()) return true;
            __result = true;
            return false;
        }
    }
}
