using System;
using System.Windows.Forms;

namespace ClientUI
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            string nome = Microsoft.VisualBasic.Interaction.InputBox("Digite seu nome:", "Entrar no GoGame");
            if (string.IsNullOrWhiteSpace(nome)) return;
            Application.Run(new MainForm(nome));
        }
    }
}
