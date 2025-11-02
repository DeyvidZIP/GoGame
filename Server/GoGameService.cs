using GoGameGrpc;
using Grpc.Core;
using Google.Protobuf.WellKnownTypes;
using System;
using System.Collections.Generic;

public class GoGameService : GoGameGrpc.GoGameService.GoGameServiceBase
{
    private static GameState estado = new GameState();
    private static object trava = new object();
    private static string jogadorPreto = "";
    private static string jogadorBranco = "";
    private const int CAPTURAS_PARA_VENCER = 5;
    private static bool mensagemVitoriaJaExibida = false;

    public override Task<RegistrarResponse> RegistrarJogador(RegistrarRequest request, ServerCallContext context)
    {
        lock (trava)
        {
            if (string.IsNullOrEmpty(jogadorPreto))
            {
                jogadorPreto = request.NomeJogador;
                return Task.FromResult(new RegistrarResponse { Cor = "preto", Mensagem = "Bem-vindo, você é o jogador PRETO." });
            }
            else if (string.IsNullOrEmpty(jogadorBranco))
            {
                jogadorBranco = request.NomeJogador;
                return Task.FromResult(new RegistrarResponse { Cor = "branco", Mensagem = "Bem-vindo, você é o jogador BRANCO." });
            }
            else
            {
                return Task.FromResult(new RegistrarResponse { Cor = "", Mensagem = "Já existem dois jogadores." });
            }
        }
    }

    public override Task<JogadaResponse> FazerJogada(JogadaRequest request, ServerCallContext context)
    {
        lock (trava)
        {
            if (estado.PartidaEncerrada)
            {
                return Task.FromResult(new JogadaResponse { Sucesso = false, Mensagem = "A partida já terminou." });
            }

            string corDoJogador = "";
            if (request.NomeJogador == jogadorPreto) corDoJogador = "preto";
            else if (request.NomeJogador == jogadorBranco) corDoJogador = "branco";
            else
            {
                return Task.FromResult(new JogadaResponse { Sucesso = false, Mensagem = "Jogador não reconhecido." });
            }

            // Checa limites
            int linha = request.Linha;
            int coluna = request.Coluna;
            if (linha < 0 || linha >= 9 || coluna < 0 || coluna >= 9)
            {
                return Task.FromResult(new JogadaResponse { Sucesso = false, Mensagem = "Posição inválida." });
            }

            if (estado.Tabuleiro[linha, coluna] != ".")
            {
                return Task.FromResult(new JogadaResponse { Sucesso = false, Mensagem = "Posição ocupada." });
            }

            // Verifica se é a vez
            if (corDoJogador != estado.JogadorAtual)
            {
                return Task.FromResult(new JogadaResponse { Sucesso = false, Mensagem = "Não é sua vez." });
            }

            // --- Coloca pedra temporariamente ---
            estado.Tabuleiro[linha, coluna] = corDoJogador == "preto" ? "P" : "B";

            // tenta capturar inimigos adjacentes
            bool capturou = CapturarAdjacentesSeSemLiberdade(linha, coluna, corDoJogador);

            // verifica se o novo grupo tem liberdades
            bool grupoTemLiberdade = TemLiberdadeGrupo(linha, coluna, corDoJogador);

            // se nao capturou e o grupo nao tem liberdade => suicidio proibido
            if (!capturou && !grupoTemLiberdade)
            {
                // desfaz a jogada
                estado.Tabuleiro[linha, coluna] = ".";
                return Task.FromResult(new JogadaResponse { Sucesso = false, Mensagem = "Jogada inválida: suicídio não permitido." });
            }

            // atualiza capturas e checa vitoria por capturas
            if (estado.CapturasPreto >= CAPTURAS_PARA_VENCER || estado.CapturasBranco >= CAPTURAS_PARA_VENCER)
            {
                estado.PartidaEncerrada = true;
            }

            // troca jogador se jogo nao acabou
            if (!estado.PartidaEncerrada)
            {
                if (estado.JogadorAtual == "preto") estado.JogadorAtual = "branco";
                else estado.JogadorAtual = "preto";
            }

            // se venceu, prepara mensagem única
            if (estado.PartidaEncerrada && !mensagemVitoriaJaExibida)
            {
                mensagemVitoriaJaExibida = true;
                if (estado.CapturasPreto >= CAPTURAS_PARA_VENCER)
                    Console.WriteLine("Pretas venceram por capturas.");
                else if (estado.CapturasBranco >= CAPTURAS_PARA_VENCER)
                    Console.WriteLine("Brancas venceram por capturas.");
            }

            return Task.FromResult(new JogadaResponse { Sucesso = true, Mensagem = "Jogada aceita." });
        }
    }

    public override Task<EstadoTabuleiro> ObterEstado(Empty request, ServerCallContext context)
    {
        lock (trava)
        {
            var resp = new EstadoTabuleiro();
            for (int i = 0; i < 9; i++)
            {
                string linha = "";
                for (int j = 0; j < 9; j++)
                    linha += estado.Tabuleiro[i, j];
                resp.Linhas.Add(linha);
            }
            resp.JogadorAtual = estado.PartidaEncerrada ? "-" : estado.JogadorAtual;
            resp.CapturasPreto = estado.CapturasPreto;
            resp.CapturasBranco = estado.CapturasBranco;
            if (estado.PartidaEncerrada)
            {
                if (estado.CapturasPreto >= CAPTURAS_PARA_VENCER) resp.Mensagem = "Pretas venceram!";
                else if (estado.CapturasBranco >= CAPTURAS_PARA_VENCER) resp.Mensagem = "Brancas venceram!";
            }
            return Task.FromResult(resp);
        }
    }

    // --- Funções auxiliares ---

    private bool CapturarAdjacentesSeSemLiberdade(int l, int c, string corJogador)
    {
        bool capturouAlgo = false;
        string corInimiga = corJogador == "preto" ? "B" : "P";

        int[,] direcoes = new int[,] { { -1,0 }, { 1,0 }, { 0,-1 }, {0,1} };

        for (int k = 0; k < 4; k++)
        {
            int nl = l + direcoes[k,0];
            int nc = c + direcoes[k,1];
            if (nl < 0 || nl >= 9 || nc < 0 || nc >= 9) continue;
            if (estado.Tabuleiro[nl, nc] != corInimiga) continue;

            if (!TemLiberdadeGrupo(nl, nc, corInimiga == "P" ? "preto" : "branco"))
            {
                int removidas = RemoverGrupo(nl, nc);
                if (corJogador == "preto") estado.CapturasPreto += removidas;
                else estado.CapturasBranco += removidas;
                capturouAlgo = true;
            }
        }
        return capturouAlgo;
    }

    private bool TemLiberdadeGrupo(int l, int c, string cor)
    {
        string simb = cor == "preto" ? "P" : "B";
        var visit = new HashSet<(int,int)>();
        return BuscaLiberdade(l, c, simb, visit);
    }

    private bool BuscaLiberdade(int l, int c, string simb, HashSet<(int,int)> visit)
    {
        if (l < 0 || l >= 9 || c < 0 || c >= 9) return false;
        if (visit.Contains((l,c))) return false;
        visit.Add((l,c));

        int[,] direcoes = new int[,] { { -1,0 }, { 1,0 }, { 0,-1 }, {0,1} };

        for (int k = 0; k < 4; k++)
        {
            int nl = l + direcoes[k,0];
            int nc = c + direcoes[k,1];
            if (nl < 0 || nl >= 9 || nc < 0 || nc >= 9) continue;
            if (estado.Tabuleiro[nl, nc] == ".") return true;
            if (estado.Tabuleiro[nl, nc] == simb)
            {
                if (!visit.Contains((nl,nc)))
                {
                    if (BuscaLiberdade(nl, nc, simb, visit)) return true;
                }
            }
        }
        return false;
    }

    private int RemoverGrupo(int l, int c)
    {
        string simb = estado.Tabuleiro[l, c];
        var grupo = new List<(int,int)>();
        Agrupar(l, c, simb, grupo);
        foreach (var p in grupo)
        {
            estado.Tabuleiro[p.Item1, p.Item2] = ".";
        }
        return grupo.Count;
    }

    private void Agrupar(int l, int c, string simb, List<(int,int)> grupo)
    {
        if (l < 0 || l >= 9 || c < 0 || c >= 9) return;
        if (estado.Tabuleiro[l, c] != simb) return;
        if (grupo.Contains((l,c))) return;
        grupo.Add((l,c));
        Agrupar(l-1, c, simb, grupo);
        Agrupar(l+1, c, simb, grupo);
        Agrupar(l, c-1, simb, grupo);
        Agrupar(l, c+1, simb, grupo);
    }
}
