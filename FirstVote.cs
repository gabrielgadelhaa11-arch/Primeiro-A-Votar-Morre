using System;
using Hazel;

namespace PrimeiroAVotarMorre
{
    internal static class FirstVote
    {
        private static bool _jaTeveVoto;

        internal static void Reset()
        {
            _jaTeveVoto = false;
        }

        internal static void OnVote(byte voterId)
        {
            if (!Plugin.Ativado || _jaTeveVoto) return;
            if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost) return;

            PlayerControl voter = Achar(voterId);
            if (voter == null || voter.Data == null) return;
            if (voter.Data.IsDead || voter.Data.Disconnected) return;

            _jaTeveVoto = true;
            string nome = voter.Data.PlayerName;

            Matar(voter);
            Avisar(nome + " foi Morto Por Votar 1º");
        }

        private static PlayerControl Achar(byte id)
        {
            foreach (PlayerControl p in PlayerControl.AllPlayerControls)
            {
                if (p != null && p.PlayerId == id) return p;
            }
            return null;
        }

        private static void Matar(PlayerControl voter)
        {
            // Avisa os clientes sem mod que esse jogador morreu (sem deixar corpo)
            if (Enum.TryParse("Exiled", out RpcCalls rpc))
            {
                var writer = AmongUsClient.Instance.StartRpcImmediately(voter.NetId, (byte)rpc, SendOption.Reliable, -1);
                AmongUsClient.Instance.FinishRpcImmediately(writer);
            }
            else
            {
                Plugin.Logger.LogError("RPC Exiled nao existe nesta versao do jogo");
            }

            // Aplica na tela do host e sincroniza os dados
            voter.Exiled();
            voter.Data.IsDead = true;
            voter.Data.SetDirtyBit(uint.MaxValue);
        }

        // Mensagem LOCAL: só o host vê
        internal static void Avisar(string msg)
        {
            Plugin.Logger.LogInfo(msg);
            if (HudManager.Instance == null) return;

            try
            {
                HudManager.Instance.Chat.AddChat(PlayerControl.LocalPlayer, msg);
            }
            catch (Exception e)
            {
                Plugin.Logger.LogError("Erro no chat: " + e.Message);
            }

            try
            {
                // Popup no canto da tela (via reflection pra nao quebrar o build)
                object notifier = typeof(HudManager).GetProperty("Notifier")?.GetValue(HudManager.Instance);
                notifier?.GetType()
                    .GetMethod("AddDisconnectMessage", new[] { typeof(string) })?
                    .Invoke(notifier, new object[] { msg });
            }
            catch (Exception e)
            {
                Plugin.Logger.LogError("Erro no popup: " + e.Message);
            }
        }
    }
}
