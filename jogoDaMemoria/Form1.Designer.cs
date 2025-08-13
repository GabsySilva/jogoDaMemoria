namespace jogoDaMemoria
{
    partial class frmJogoDaMemoria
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmJogoDaMemoria));
            lblJogoDaMemoria = new Label();
            btnFacil = new Button();
            btnMedio = new Button();
            btnDificil = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // lblJogoDaMemoria
            // 
            lblJogoDaMemoria.BackColor = Color.Transparent;
            lblJogoDaMemoria.FlatStyle = FlatStyle.Flat;
            lblJogoDaMemoria.Font = new Font("Showcard Gothic", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblJogoDaMemoria.ForeColor = SystemColors.WindowText;
            lblJogoDaMemoria.Location = new Point(-61, 31);
            lblJogoDaMemoria.Name = "lblJogoDaMemoria";
            lblJogoDaMemoria.Size = new Size(712, 92);
            lblJogoDaMemoria.TabIndex = 0;
            lblJogoDaMemoria.Text = "Jogo da Memória";
            lblJogoDaMemoria.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnFacil
            // 
            btnFacil.BackColor = Color.Transparent;
            btnFacil.FlatAppearance.BorderSize = 0;
            btnFacil.FlatStyle = FlatStyle.Flat;
            btnFacil.Font = new Font("Cooper Black", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFacil.ForeColor = Color.Transparent;
            btnFacil.Location = new Point(209, 126);
            btnFacil.Name = "btnFacil";
            btnFacil.Size = new Size(186, 44);
            btnFacil.TabIndex = 1;
            btnFacil.Text = "Fácil";
            btnFacil.UseVisualStyleBackColor = false;
            btnFacil.Click += btnFacil_Click;
            // 
            // btnMedio
            // 
            btnMedio.BackColor = Color.Transparent;
            btnMedio.FlatAppearance.BorderSize = 0;
            btnMedio.FlatStyle = FlatStyle.Flat;
            btnMedio.Font = new Font("Cooper Black", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMedio.ForeColor = SystemColors.Window;
            btnMedio.Location = new Point(209, 190);
            btnMedio.Name = "btnMedio";
            btnMedio.Size = new Size(186, 44);
            btnMedio.TabIndex = 2;
            btnMedio.Text = "Médio";
            btnMedio.UseVisualStyleBackColor = false;
            btnMedio.Click += btnMedio_Click;
            // 
            // btnDificil
            // 
            btnDificil.BackColor = Color.Transparent;
            btnDificil.FlatAppearance.BorderSize = 0;
            btnDificil.FlatStyle = FlatStyle.Flat;
            btnDificil.Font = new Font("Cooper Black", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDificil.ForeColor = SystemColors.Window;
            btnDificil.Location = new Point(209, 257);
            btnDificil.Name = "btnDificil";
            btnDificil.Size = new Size(186, 44);
            btnDificil.TabIndex = 3;
            btnDificil.Text = "Difícil";
            btnDificil.UseVisualStyleBackColor = false;
            btnDificil.Click += btnDificil_Click;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ControlDarkDark;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.Window;
            button1.Location = new Point(493, 332);
            button1.Name = "button1";
            button1.Size = new Size(89, 34);
            button1.TabIndex = 4;
            button1.Text = "Sair";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // frmJogoDaMemoria
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuText;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(594, 378);
            Controls.Add(button1);
            Controls.Add(btnDificil);
            Controls.Add(btnMedio);
            Controls.Add(btnFacil);
            Controls.Add(lblJogoDaMemoria);
            Cursor = Cursors.Hand;
            Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmJogoDaMemoria";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Jogo da Memória";
            ResumeLayout(false);
        }

        #endregion

        private Label lblJogoDaMemoria;
        private Button btnFacil;
        private Button btnMedio;
        private Button btnDificil;
        private Button button1;
    }
}
