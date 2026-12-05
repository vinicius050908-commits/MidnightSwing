using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace JogoViPi
{
    public class Player : PictureBox
    {
        private int velocidade = 15;
        public List<Bullet> Balas { get; set; } = new List<Bullet>();
        public int Vida { get; set; } = 3;

        public Player()
        {
            Size = new Size(150, 150);
            SizeMode = PictureBoxSizeMode.StretchImage;
            BackColor = Color.Transparent;

            string caminhoImagem = Path.Combine(
                Application.StartupPath,
                "assets",
                "gato2.png"
            );

            Image = Image.FromFile(caminhoImagem);
        }

        public void MoverEsquerda()
        {
            if (Left - velocidade >= 0)
                Left -= velocidade;
        }

        public void MoverDireita()
        {
            if (Parent != null && Right + velocidade <= Parent.ClientSize.Width)
                Left += velocidade;
        }

        public void MoverCima()
        {
            if (Top - velocidade >= 0)
                Top -= velocidade;
        }

        public void MoverBaixo()
        {
            if (Parent != null && Bottom + velocidade <= Parent.ClientSize.Height)
                Top += velocidade;
        }
        public Bullet Atirar()
        {
            Bullet disparo = new Bullet(Right, Top + Height / 2);
            Balas.Add(disparo);
            return disparo;
        }
    }
}