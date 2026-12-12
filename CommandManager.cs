using System;

namespace PrimeiroAVotarMorre.Commands
{
    internal static class CommandManager
    {
        internal static bool TryHandle(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return false;

            string[] partes = texto.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (!partes[0].Equals("/primeiro", StringComparison.OrdinalIgnoreCase)) return false;

            if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost)
            {
                FirstVote.Avisar("Apenas o host pode usar este comando.");
                return true;
            }

            string opcao = partes.Length > 1 ? partes[1].ToLowerInvariant() : "";
            if (opcao == "on") Plugin.Ativado = true;
            else if (opcao == "off") Plugin.Ativado = false;

            FirstVote.Avisar("Primeiro a votar morre: " + (Plugin.Ativado ? "LIGADO" : "DESLIGADO"));
            return true;
        }
    }
}
