using System;
using System.Windows.Forms;

namespace JogoViPi
{
    public partial class Vitoria : Form
    {
        public Vitoria(int pontuacao)
        {
            InitializeComponent();

            lblResultado.Text = "Pontuação: " + pontuacao;
        }
     }
}