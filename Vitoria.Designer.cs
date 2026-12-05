namespace JogoViPi
{
    partial class Vitoria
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
            btnSair = new Button();
            lblResultado = new Label();
            lblTitulo = new Label();
            btnReniciar = new Button();
            SuspendLayout();
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.FromArgb(128, 28, 44);
            btnSair.DialogResult = DialogResult.Cancel;
            btnSair.FlatStyle = FlatStyle.Flat;
            btnSair.Font = new Font("Georgia", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSair.ForeColor = SystemColors.ButtonHighlight;
            btnSair.Location = new Point(202, 250);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(178, 52);
            btnSair.TabIndex = 7;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Georgia", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResultado.ForeColor = SystemColors.ButtonHighlight;
            lblResultado.Location = new Point(206, 115);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(170, 27);
            lblResultado.TabIndex = 6;
            lblResultado.Text = "Pontuação: 100";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Palatino Linotype", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.FromArgb(212, 175, 55);
            lblTitulo.Location = new Point(191, 51);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(200, 50);
            lblTitulo.TabIndex = 5;
            lblTitulo.Text = "VITÓRIA!";
            // 
            // btnReniciar
            // 
            btnReniciar.BackColor = Color.FromArgb(212, 175, 55);
            btnReniciar.DialogResult = DialogResult.OK;
            btnReniciar.FlatStyle = FlatStyle.Flat;
            btnReniciar.Font = new Font("Georgia", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReniciar.ForeColor = Color.FromArgb(33, 25, 39);
            btnReniciar.Location = new Point(202, 185);
            btnReniciar.Name = "btnReniciar";
            btnReniciar.Size = new Size(178, 52);
            btnReniciar.TabIndex = 4;
            btnReniciar.Text = "Jogar novamente";
            btnReniciar.UseVisualStyleBackColor = false;
            // 
            // Vitoria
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
            MinimizeBox = false;
            Name = "Vitoria";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Vitoria";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSair;
        private Label lblResultado;
        private Label lblTitulo;
        private Button btnReniciar;
    }
}