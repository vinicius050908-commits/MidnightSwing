using System;
using System.Drawing;

namespace JogoViPi
{
    public class EnemyRapido : Enemy
    {
        private int direcaoVertical = 1;

        public EnemyRapido(int x, int y)
            : base(x, y, "NotaCorrompida.png")
        {
            Velocidade = 8;
            Vida = 1;
            Size = new Size(100, 100);
        }

        public override void Mover()
        {
            base.Mover();

            Top += direcaoVertical * 3;

            if (Parent != null &&
                (Top <= 0 || Top + Height >= Parent.ClientSize.Height))
            {
                direcaoVertical *= -1;
            }
        }
    }
}