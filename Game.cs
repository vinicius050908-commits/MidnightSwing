using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JogoViPi
{
    public partial class Game : Form
    {
        private Player jogador = new Player();

        private List<Enemy> inimigos = new List<Enemy>();
        private Random random = new Random();
        private int contadorSpawn = 0;
        private int pontuacao = 0;
        private Label lblPontuacao = new Label();
        private Label lblVida = new Label();
        private List<Bullet> disparosInimigos = new List<Bullet>();

        private System.Windows.Forms.Timer timerJogo =
            new System.Windows.Forms.Timer();

        public Game()
        {
            InitializeComponent();

            DoubleBuffered = true;
            KeyPreview = true;

            KeyDown += Game_KeyDown;
            FormClosed += (s, e) => Application.Exit();

            iniciarJogo();
        }

        private void Game_KeyDown(object? sender, KeyEventArgs e)
        {
            if (!timerJogo.Enabled)
                return;

            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A)
                jogador.MoverEsquerda();

            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D)
                jogador.MoverDireita();

            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.W)
                jogador.MoverCima();

            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S)
                jogador.MoverBaixo();

            if (e.KeyCode == Keys.Space)
            {
                Bullet disparo = jogador.Atirar();
                Controls.Add(disparo);
            }
        }

        private void Game_Load(object sender, EventArgs e)
        {
        }

        private void iniciarJogo()
        {
            jogador.Location = new Point(100, 360);
            Controls.Add(jogador);

            ConfigurarPlacar();

            timerJogo.Interval = 30;
            timerJogo.Tick += TimerJogo_Tick;
            timerJogo.Start();
        }

        private void ReiniciarJogo()
        {
            for (int i = disparosInimigos.Count - 1; i >= 0; i--)
            {
                Controls.Remove(disparosInimigos[i]);
                disparosInimigos[i].Dispose();
                disparosInimigos.RemoveAt(i);
            }

            for (int i = inimigos.Count - 1; i >= 0; i--)
            {
                RemoverInimigo(inimigos[i]);
            }

            for (int i = jogador.Balas.Count - 1; i >= 0; i--)
            {
                RemoverDisparo(jogador.Balas[i]);
            }

            pontuacao = 0;
            contadorSpawn = 0;
            jogador.Vida = 3;

            jogador.Location = new Point(100, 360);

            lblPontuacao.Text = "Pontuação: 0 / 100";
            lblVida.Text = "Vidas: ♥ ♥ ♥";

            Show();
            timerJogo.Start();
        }

        private void FinalizarJogo(Form tela)
        {
            timerJogo.Stop();
            Hide();

            DialogResult resultado = tela.ShowDialog();
            tela.Dispose();

            if (resultado == DialogResult.OK)
            {
                ReiniciarJogo();
            }
            else
            {
                Application.Exit();
            }
        }

        private void ConfigurarPlacar()
        {
            Panel moldura = new Panel();
            moldura.Size = new Size(340, 115);
            moldura.Location = new Point(15, 15);
            moldura.BackColor = Color.Goldenrod;

            Panel painel = new Panel();
            painel.Size = new Size(334, 109);
            painel.Location = new Point(3, 3);
            painel.BackColor = Color.FromArgb(30, 15, 30);

            lblPontuacao.Text = "Pontuação: 0 / 100";
            lblPontuacao.Font = new Font("Georgia", 16, FontStyle.Bold);
            lblPontuacao.ForeColor = Color.FromArgb(230, 190, 110);
            lblPontuacao.AutoSize = true;
            lblPontuacao.Location = new Point(15, 15);
            lblPontuacao.BackColor = Color.Transparent;

            lblVida.Text = "Vidas: ♥ ♥ ♥";
            lblVida.Font = new Font("Segoe UI Symbol", 18);
            lblVida.ForeColor = Color.IndianRed;
            lblVida.AutoSize = true;
            lblVida.Location = new Point(15, 55);
            lblVida.BackColor = Color.Transparent;

            painel.Controls.Add(lblPontuacao);
            painel.Controls.Add(lblVida);

            moldura.Controls.Add(painel);
            Controls.Add(moldura);

            moldura.BringToFront();
        }

        private void CriarInimigo()
        {
            int x = ClientSize.Width;
            int y = random.Next(0, Math.Max(1, ClientSize.Height - 200));

            Enemy inimigo;

            if (random.Next(0, 100) < 30)
            {
                inimigo = new EnemyRapido(x, y);
            }
            else
            {
                inimigo = new Enemy(x, y);
            }

            inimigos.Add(inimigo);
            Controls.Add(inimigo);
        }

        private void RemoverInimigo(Enemy inimigo)
        {
            Controls.Remove(inimigo);
            inimigos.Remove(inimigo);
            inimigo.Dispose();
        }

        private void RemoverDisparo(Bullet disparo)
        {
            Controls.Remove(disparo);
            jogador.Balas.Remove(disparo);
            disparo.Dispose();
        }

        private void AtaqueInimigo(Enemy inimigo)
        {
            if (inimigo is EnemyRapido)
                return;

            inimigo.ContadorAtaque++;

            if (inimigo.ContadorAtaque >= 80)
            {
                Bullet nota = new Bullet(
                    inimigo.Left - 50,
                    inimigo.Top + inimigo.Height / 2,
                    true
                );

                disparosInimigos.Add(nota);
                Controls.Add(nota);

                inimigo.ContadorAtaque = 0;
            }
        }

        private void TimerJogo_Tick(object? sender, EventArgs e)
        {
            for (int i = disparosInimigos.Count - 1; i >= 0; i--)
            {
                Bullet nota = disparosInimigos[i];

                nota.Mover();

                if (nota.Right <= 0)
                {
                    Controls.Remove(nota);
                    disparosInimigos.RemoveAt(i);
                    nota.Dispose();
                    continue;
                }

                if (nota.Bounds.IntersectsWith(jogador.Bounds))
                {
                    jogador.Vida--;

                    lblVida.Text = "Vidas: " +
                        new string('♥', jogador.Vida).Replace("♥", "♥ ").Trim();

                    Controls.Remove(nota);
                    disparosInimigos.RemoveAt(i);
                    nota.Dispose();

                    if (jogador.Vida <= 0)
                    {
                        FinalizarJogo(new GameOver(pontuacao));
                        return;
                    }
                }
            }

            for (int i = jogador.Balas.Count - 1; i >= 0; i--)
            {
                Bullet bala = jogador.Balas[i];

                bala.Mover();

                if (bala.Left >= ClientSize.Width)
                {
                    RemoverDisparo(bala);
                }
            }

            contadorSpawn++;

            if (contadorSpawn >= 50)
            {
                CriarInimigo();
                contadorSpawn = 0;
            }

            for (int i = inimigos.Count - 1; i >= 0; i--)
            {
                Enemy inimigo = inimigos[i];

                inimigo.Mover();
                AtaqueInimigo(inimigo);

                if (inimigo.Right <= 0)
                {
                    RemoverInimigo(inimigo);
                    continue;
                }

                for (int j = jogador.Balas.Count - 1; j >= 0; j--)
                {
                    Bullet disparo = jogador.Balas[j];

                    if (disparo.Bounds.IntersectsWith(inimigo.Bounds))
                    {
                        inimigo.ReceberDano();
                        RemoverDisparo(disparo);
                        break;
                    }
                }

                if (inimigo.EstaMorto())
                {
                    pontuacao += 10;
                    lblPontuacao.Text = "Pontuação: " + pontuacao + " / 100";

                    RemoverInimigo(inimigo);

                    if (pontuacao >= 100)
                    {
                        FinalizarJogo(new Vitoria(pontuacao));
                        return;
                    }

                    continue;
                }

                if (inimigo.Bounds.IntersectsWith(jogador.Bounds))
                {
                    jogador.Vida--;

                    lblVida.Text = "Vidas: " +
                        new string('♥', jogador.Vida).Replace("♥", "♥ ").Trim();

                    RemoverInimigo(inimigo);

                    if (jogador.Vida <= 0)
                    {
                        FinalizarJogo(new GameOver(pontuacao));
                        return;
                    }
                }
            }
        }
    }
}