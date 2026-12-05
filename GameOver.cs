using System;
using System.Windows.Forms;

namespace JogoViPi
{
    public partial class GameOver : Form
    {
        public GameOver(int pontuacao)
        {
            InitializeComponent();

            lblResultado.Text = "Pontuação: " + pontuacao;
        }
    }
}