using System;
using HarmonyLib;

namespace PrimeiroAVotarMorre.Patches
{
    [HarmonyPatch(typeof(MeetingHud), "Start")]
    internal static class MeetingStartPatch
    {
        public static void Postfix()
        {
            FirstVote.Reset();
        }
    }

    [HarmonyPatch(typeof(MeetingHud), "Update")]
    internal static class MeetingUpdatePatch
    {
        public static void Postfix(MeetingHud __instance)
        {
            try
            {
                FirstVote.Tick(__instance);
            }
            catch (Exception e)
            {
                Plugin.Logger.LogError("Erro na reuniao: " + e);
            }
        }
    }
}
