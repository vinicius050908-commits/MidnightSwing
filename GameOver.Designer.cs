namespace JogoViPi
{
    partial class GameOver
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnReniciar = new Button();
            lblTitulo = new Label();
            lblResultado = new Label();
            btnSair = new Button();
            SuspendLayout();
            // 
            // btnReniciar
            // 
            btnReniciar.BackColor = Color.FromArgb(212, 175, 55);
            btnReniciar.DialogResult = DialogResult.OK;
            btnReniciar.FlatStyle = FlatStyle.Flat;
            btnReniciar.Font = new Font("Georgia", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReniciar.ForeColor = Color.FromArgb(33, 25, 39);
            btnReniciar.Location = new Point(202, 186);
            btnReniciar.Name = "btnReniciar";
            btnReniciar.Size = new Size(178, 52);
            btnReniciar.TabIndex = 0;
            btnReniciar.Text = "Jogar novamente";
            btnReniciar.UseVisualStyleBackColor = false;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Palatino Linotype", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.FromArgb(212, 175, 55);
            lblTitulo.Location = new Point(162, 52);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(258, 50);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "GAME OVER";
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Georgia", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResultado.ForeColor = SystemColors.ButtonHighlight;
            lblResultado.Location = new Point(218, 116);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(146, 27);
            lblResultado.TabIndex = 2;
            lblResultado.Text = "Pontuação: 0";
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.FromArgb(128, 28, 44);
            btnSair.DialogResult = DialogResult.Cancel;
            btnSair.FlatStyle = FlatStyle.Flat;
            btnSair.Font = new Font("Georgia", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSair.ForeColor = SystemColors.ButtonHighlight;
            btnSair.Location = new Point(202, 251);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(178, 52);
            btnSair.TabIndex = 3;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            // 
            // GameOver
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(33, 25, 39);
            ClientSize = new Size(582, 353);
            Controls.Add(btnSair);
            Controls.Add(lblResultado);
            Controls.Add(lblTitulo);
            Controls.Add(btnReniciar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "GameOver";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GameOver";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnReniciar;
        private Label lblTitulo;
        private Label lblResultado;
        private Button btnSair;
    }
}