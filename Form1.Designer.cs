namespace JogoViPi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btn_jogar = new Button();
            Logo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)Logo).BeginInit();
            SuspendLayout();
            // 
            // btn_jogar
            // 
            btn_jogar.BackColor = Color.FromArgb(128, 28, 44);
            btn_jogar.FlatStyle = FlatStyle.Flat;
            btn_jogar.Font = new Font("Georgia", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_jogar.ForeColor = Color.FromArgb(245, 235, 210);
            btn_jogar.Location = new Point(444, 376);
            btn_jogar.Name = "btn_jogar";
            btn_jogar.Size = new Size(294, 84);
            btn_jogar.TabIndex = 0;
            btn_jogar.Text = "Jogar";
            btn_jogar.UseVisualStyleBackColor = false;
            btn_jogar.Click += btn_jogar_Click;
            // 
            // Logo
            // 
            Logo.BackColor = Color.Transparent;
            Logo.BackgroundImage = Properties.Resources.Logo_Jazz_Noir_MidnightSwing;
            Logo.BackgroundImageLayout = ImageLayout.Stretch;
            Logo.ErrorImage = null;
            Logo.Location = new Point(232, 12);
            Logo.Name = "Logo";
            Logo.Size = new Size(719, 314);
            Logo.TabIndex = 2;
            Logo.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 24, 48);
            BackgroundImage = Properties.Resources.Clube_Jazz_à_Meia_Noite;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1182, 653);
            Controls.Add(Logo);
            Controls.Add(btn_jogar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MidnightSwing";
            ((System.ComponentModel.ISupportInitialize)Logo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btn_jogar;
        private PictureBox Logo;
    }
}
