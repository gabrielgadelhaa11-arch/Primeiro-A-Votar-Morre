using System;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using PrimeiroAVotarMorre.Patches;

namespace PrimeiroAVotarMorre
{
    [BepInPlugin(Id, "PrimeiroAVotarMorre", "1.0.0")]
    [BepInProcess("Among Us.exe")]
    public class Plugin : BasePlugin
    {
        public const string Id = "chip.primeiroavotarmorre";

        internal static ManualLogSource Logger;
        internal static bool Ativado = true;

        private readonly Harmony _harmony = new Harmony(Id);

        public override void Load()
        {
            Logger = Log;

            Aplicar(typeof(MeetingStartPatch));
            Aplicar(typeof(CastVotePatch));
            Aplicar(typeof(ChatSendPatch));
            ModdedPatch.Aplicar(_harmony);

            Logger.LogInfo("PrimeiroAVotarMorre carregado!");
        }

        private void Aplicar(Type patch)
        {
            try
            {
                _harmony.CreateClassProcessor(patch).Patch();
            }
            catch (Exception e)
            {
                Logger.LogError("Falha no patch " + patch.Name + ": " + e);
            }
        }
    }
}
