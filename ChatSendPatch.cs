using HarmonyLib;
using PrimeiroAVotarMorre.Commands;

namespace PrimeiroAVotarMorre.Patches
{
    [HarmonyPatch(typeof(ChatController), "SendChat")]
    internal static class ChatSendPatch
    {
        public static bool Prefix(ChatController __instance)
        {
            string texto = __instance.freeChatField.textArea.text;
            if (!CommandManager.TryHandle(texto)) return true;

            __instance.freeChatField.textArea.SetText("");
            return false;
        }
    }
}
