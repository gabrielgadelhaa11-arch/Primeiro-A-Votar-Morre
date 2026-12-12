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

    [HarmonyPatch(typeof(MeetingHud), "CastVote")]
    internal static class CastVotePatch
    {
        // __0 = id de quem votou
        public static void Postfix(byte __0)
        {
            FirstVote.OnVote(__0);
        }
    }
}
