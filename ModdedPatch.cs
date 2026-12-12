using System;
using HarmonyLib;

namespace PrimeiroAVotarMorre.Patches
{
    // Marca a sala como modded pro anticheat do servidor (padrao dos mods host only)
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

        public static void VersionPostfix(ref int __result)
        {
            var client = AmongUsClient.Instance;
            if (client != null && client.NetworkMode != NetworkModes.OnlineGame) return;
            if (__result % 50 < 25) __result += 25;
        }

        public static bool ModdedPrefix(ref bool __result)
        {
            __result = true;
            return false;
        }
    }
}
