using System;
using Hazel;
using UnityEngine;

namespace PrimeiroAVotarMorre
{
    internal static class FirstVote
    {
        private const float Atraso = 1.5f;

        private static bool _jaTeveVoto;
        private static bool _avisouAtivo;
        private static int _alvo = -1;
        private static float _hora;

        internal static void Reset()
        {
            _jaTeveVoto = false;
            _avisouAtivo = false;
            _alvo = -1;
        }

        // Só LÊ os votos, não mexe na votação
        internal static void Tick(MeetingHud meeting)
        {
            if (!Plugin.Ativado) return;
            if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost) return;
            if (HudManager.Instance == null || PlayerControl.LocalPlayer == null) return;

            if (!_avisouAtivo)
            {
                _avisouAtivo = true;
                Avisar("Mod ativo: o 1º a votar morre");
            }

            // Morte separada do voto: espera o voto aparecer primeiro
            if (_alvo >= 0)
            {
                if (Time.time < _hora) return;

                PlayerControl morto = Achar((byte)_alvo);
                _alvo = -1;
                if (!Vivo(morto)) return;

                string nome = morto.Data.PlayerName;
                Matar(morto);
                Avisar(nome + " foi Morto Por Votar 1º");
                return;
            }

            if (_jaTeveVoto || meeting.playerStates == null) return;

            foreach (PlayerVoteArea area in meeting.playerStates)
            {
                if (area == null) continue;

                // 255 = nao votou, 254 = perdeu o voto, 252 = morto
                int voto = area.VotedFor;
                if (voto == 255 || voto == 254 || voto == 252) continue;

                PlayerControl quem = Achar(area.TargetPlayerId);
                if (!Vivo(quem)) continue;

                _jaTeveVoto = true;
                _alvo = quem.PlayerId;
                _hora = Time.time + Atraso;
                return;
            }
        }

        private static bool Vivo(PlayerControl p)
        {
            return p != null && p.Data != null && !p.Data.IsDead && !p.Data.Disconnected;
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
