using System;
using System.Drawing;
using System.Windows.Forms;

namespace JogoViPi
{
    public class Bullet : PictureBox
    {
        public int Velocidade { get; set; } = 20;
        private bool inimiga;

        public Bullet(int x, int y, bool inimiga = false)
        {
            this.inimiga = inimiga;

            Size = new Size(50, 50);
            BackColor = Color.Transparent;
            Location = new Point(x, y);

            if (inimiga)
                Velocidade = 10;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using Font fonte = new Font("Segoe UI Symbol", 22);

            if (inimiga)
                e.Graphics.DrawString("♫", fonte, Brushes.Violet, 0, 0);
            else
                e.Graphics.DrawString("♪", fonte, Brushes.Gold, 0, 0);
        }

        public void Mover()
        {
            if (inimiga)
                Left -= Velocidade;
            else
                Left += Velocidade;
        }
    }
}