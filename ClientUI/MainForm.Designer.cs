namespace ClientUI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblJogador;
        private System.Windows.Forms.Label lblVez;
        private System.Windows.Forms.Label lblCapturas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblJogador = new System.Windows.Forms.Label();
            this.lblVez = new System.Windows.Forms.Label();
            this.lblCapturas = new System.Windows.Forms.Label();
            this.SuspendLayout();
            
            // lblJogador

            this.lblJogador.AutoSize = true;
            this.lblJogador.Location = new System.Drawing.Point(20, 15);
            this.lblJogador.Name = "lblJogador";
            this.lblJogador.Size = new System.Drawing.Size(120, 15);
            this.lblJogador.Text = "Jogador: (aguardando)";
            
            // lblVez

            this.lblVez.AutoSize = true;
            this.lblVez.Location = new System.Drawing.Point(20, 40);
            this.lblVez.Name = "lblVez";
            this.lblVez.Size = new System.Drawing.Size(100, 15);
            this.lblVez.Text = "Vez do jogador: -";
             
            // lblCapturas
            this.lblCapturas.AutoSize = true;
            this.lblCapturas.Location = new System.Drawing.Point(20, 65);
            this.lblCapturas.Name = "lblCapturas";
            this.lblCapturas.Size = new System.Drawing.Size(200, 15);
            this.lblCapturas.Text = "Capturas - Preto: 0 | Branco: 0";
             
            // MainForm 
            this.ClientSize = new System.Drawing.Size(600, 720);
            this.BackColor = System.Drawing.Color.BurlyWood;
            this.Controls.Add(this.lblJogador);
            this.Controls.Add(this.lblVez);
            this.Controls.Add(this.lblCapturas);
            this.Name = "MainForm";
            this.Text = "GoGame - Cliente";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
