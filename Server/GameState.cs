using System;

public class GameState
{
    public string[,] Tabuleiro { get; set; }
    public string JogadorAtual { get; set; }
    public int CapturasPreto { get; set; }
    public int CapturasBranco { get; set; }
    public bool PartidaEncerrada { get; set; }

    public GameState()
    {
        Tabuleiro = new string[9,9];
        Reiniciar();
    }

    public void Reiniciar()
    {
        for (int i = 0; i < 9; i++)
            for (int j = 0; j < 9; j++)
                Tabuleiro[i,j] = ".";

        JogadorAtual = "preto";
        CapturasPreto = 0;
        CapturasBranco = 0;
        PartidaEncerrada = false;
    }
}
