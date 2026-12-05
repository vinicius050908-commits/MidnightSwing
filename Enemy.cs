using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace JogoViPi
{
    public class Enemy : PictureBox
    {
        public int Velocidade { get; set; } = 4;
        public int Vida { get; set; } = 5;
        public int ContadorAtaque { get; set; } = 0;

        public Enemy(int x, int y, string imagem = "MusicoFantasma.png")
        {
            Size = new Size(200, 200);
            SizeMode = PictureBoxSizeMode.StretchImage;
            BackColor = Color.Transparent;

            string caminhoImagem = Path.Combine(
                Application.StartupPath,
                "assets",
                imagem
            );

            if (File.Exists(caminhoImagem))
            {
                Image = Image.FromFile(caminhoImagem);
            }
            else
            {
                BackColor = Color.Red;
            }

            Left = x;
            Top = y;
        }

        public virtual void Mover()
        {
            Left -= Velocidade;
        }

        public void ReceberDano(int dano = 1)
        {
            Vida -= dano;
        }
        public bool EstaMorto()
        {
            return Vida <= 0;
        }
    }
}