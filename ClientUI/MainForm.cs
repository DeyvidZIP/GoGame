using GoGameGrpc;
using Grpc.Net.Client;
using Google.Protobuf.WellKnownTypes;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ClientUI
{
    public partial class MainForm : Form
    {
        private GoGameService.GoGameServiceClient clienteGrpc;
        private string nomeJogador;
        private string corJogador;
        private System.Windows.Forms.Timer timerAtualizacao;
        private bool jogoFinalizado = false;
        private const int tamanho = 9;
        private int margem = 120;
        private int espaco = 50;
        private string[,] tabuleiro = new string[tamanho, tamanho];
        private int capturasPretas = 0;
        private int capturasBrancas = 0;
        private string jogadorDaVez = "";

        public MainForm(string nome)
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            for (int i = 0; i < tamanho; i++)
                for (int j = 0; j < tamanho; j++)
                    tabuleiro[i, j] = ".";

            nomeJogador = string.IsNullOrWhiteSpace(nome) ? "Jogador" : nome;

            var canal = GrpcChannel.ForAddress("http://localhost:5050");
            clienteGrpc = new GoGameService.GoGameServiceClient(canal);

            RegistrarNoServidor();

            timerAtualizacao = new System.Windows.Forms.Timer();
            timerAtualizacao.Interval = 1000;
            timerAtualizacao.Tick += AtualizarTabuleiro;
            timerAtualizacao.Start();
        }

        private void RegistrarNoServidor()
        {
            try
            {
                var req = new RegistrarRequest { NomeJogador = nomeJogador };
                var resp = clienteGrpc.RegistrarJogador(req);
                corJogador = resp.Cor;
                if (string.IsNullOrWhiteSpace(corJogador)) corJogador = "observador";
                lblJogador.Text = "Jogador: " + nomeJogador + " (" + corJogador + ")";
                MessageBox.Show(resp.Mensagem, "Registro");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar: " + ex.Message);
            }
        }

        private void AtualizarTabuleiro(object? sender, EventArgs e)
        {
            if (jogoFinalizado) return;

            try
            {
                var estado = clienteGrpc.ObterEstado(new Empty());

                for (int i = 0; i < tamanho; i++)
                {
                    string linha = estado.Linhas[i];
                    for (int j = 0; j < tamanho; j++)
                        tabuleiro[i, j] = linha[j].ToString();
                }

                jogadorDaVez = estado.JogadorAtual;
                capturasPretas = estado.CapturasPreto;
                capturasBrancas = estado.CapturasBranco;

                lblVez.Text = "Vez do jogador: " + (string.IsNullOrWhiteSpace(jogadorDaVez) ? "-" : jogadorDaVez);
                lblCapturas.Text = "Capturas - Preto: " + capturasPretas + " | Branco: " + capturasBrancas;

                if (!string.IsNullOrEmpty(estado.Mensagem))
                {
                    jogoFinalizado = true;
                    timerAtualizacao.Stop();
                    MessageBox.Show(estado.Mensagem, "Fim de jogo");
                }

                this.Invalidate();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro atualizar: " + ex.Message);
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);

            if (jogoFinalizado) return;

            int coluna = (e.X - margem + espaco / 2) / espaco;
            int linha = (e.Y - margem + espaco / 2) / espaco;

            if (linha < 0 || linha >= tamanho || coluna < 0 || coluna >= tamanho) return;

            if (jogadorDaVez != corJogador)
            {
                MessageBox.Show("Ainda não é sua vez.");
                return;
            }

            try
            {
                var req = new JogadaRequest { Linha = linha, Coluna = coluna, NomeJogador = nomeJogador };
                var resp = clienteGrpc.FazerJogada(req);
                if (!resp.Sucesso)
                {
                    MessageBox.Show(resp.Mensagem);
                }
                else
                {
                    AtualizarTabuleiro(null, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao enviar jogada: " + ex.Message);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            for (int i = 0; i < tamanho; i++)
            {
                g.DrawLine(Pens.Black, margem, margem + i * espaco, margem + (tamanho - 1) * espaco, margem + i * espaco);
                g.DrawLine(Pens.Black, margem + i * espaco, margem, margem + i * espaco, margem + (tamanho - 1) * espaco);
            }

            for (int i = 0; i < tamanho; i++)
            {
                for (int j = 0; j < tamanho; j++)
                {
                    if (tabuleiro[i, j] == "P")
                    {
                        g.FillEllipse(Brushes.Black, margem + j * espaco - 12, margem + i * espaco - 12, 24, 24);
                    }
                    else if (tabuleiro[i, j] == "B")
                    {
                        g.FillEllipse(Brushes.White, margem + j * espaco - 12, margem + i * espaco - 12, 24, 24);
                        g.DrawEllipse(Pens.Black, margem + j * espaco - 12, margem + i * espaco - 12, 24, 24);
                    }
                }
            }
        }
    }
}
