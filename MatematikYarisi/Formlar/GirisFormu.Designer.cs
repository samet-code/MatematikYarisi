namespace MatematikYarisi
{
    partial class GirisFormu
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
            pnlBaslik = new Panel();
            lblBaslik = new Label();
            tabGirisKayit = new TabControl();
            tabGiris = new TabPage();
            lblGirisKullaniciAdi = new Label();
            txtGirisKullaniciAdi = new TextBox();
            lblGirisParola = new Label();
            txtGirisParola = new TextBox();
            btnGirisYap = new Button();
            tabKayit = new TabPage();
            lblKayitKullaniciAdi = new Label();
            txtKayitKullaniciAdi = new TextBox();
            lblKayitParola = new Label();
            txtKayitParola = new TextBox();
            lblKayitParolaTekrar = new Label();
            txtKayitParolaTekrar = new TextBox();
            btnKayitOl = new Button();
            pnlBaslik.SuspendLayout();
            tabGirisKayit.SuspendLayout();
            tabGiris.SuspendLayout();
            tabKayit.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBaslik
            // 
            pnlBaslik.BackColor = Color.FromArgb(31, 78, 121);
            pnlBaslik.Controls.Add(lblBaslik);
            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Location = new Point(0, 0);
            pnlBaslik.Name = "pnlBaslik";
            pnlBaslik.Size = new Size(384, 70);
            pnlBaslik.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.Dock = DockStyle.Fill;
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(0, 0);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(384, 70);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Matematik Yarışı";
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tabGirisKayit
            // 
            tabGirisKayit.Controls.Add(tabGiris);
            tabGirisKayit.Controls.Add(tabKayit);
            tabGirisKayit.Location = new Point(16, 86);
            tabGirisKayit.Name = "tabGirisKayit";
            tabGirisKayit.SelectedIndex = 0;
            tabGirisKayit.Size = new Size(352, 270);
            tabGirisKayit.TabIndex = 1;
            tabGirisKayit.SelectedIndexChanged += tabGirisKayit_SelectedIndexChanged;
            // 
            // tabGiris
            // 
            tabGiris.Controls.Add(lblGirisKullaniciAdi);
            tabGiris.Controls.Add(txtGirisKullaniciAdi);
            tabGiris.Controls.Add(lblGirisParola);
            tabGiris.Controls.Add(txtGirisParola);
            tabGiris.Controls.Add(btnGirisYap);
            tabGiris.Location = new Point(4, 24);
            tabGiris.Name = "tabGiris";
            tabGiris.Padding = new Padding(3);
            tabGiris.Size = new Size(344, 242);
            tabGiris.TabIndex = 0;
            tabGiris.Text = "Giriş Yap";
            tabGiris.UseVisualStyleBackColor = true;
            // 
            // lblGirisKullaniciAdi
            // 
            lblGirisKullaniciAdi.AutoSize = true;
            lblGirisKullaniciAdi.Location = new Point(20, 24);
            lblGirisKullaniciAdi.Name = "lblGirisKullaniciAdi";
            lblGirisKullaniciAdi.Size = new Size(76, 15);
            lblGirisKullaniciAdi.TabIndex = 0;
            lblGirisKullaniciAdi.Text = "Kullanıcı adı:";
            // 
            // txtGirisKullaniciAdi
            // 
            txtGirisKullaniciAdi.Location = new Point(20, 44);
            txtGirisKullaniciAdi.MaxLength = 20;
            txtGirisKullaniciAdi.Name = "txtGirisKullaniciAdi";
            txtGirisKullaniciAdi.Size = new Size(304, 23);
            txtGirisKullaniciAdi.TabIndex = 1;
            // 
            // lblGirisParola
            // 
            lblGirisParola.AutoSize = true;
            lblGirisParola.Location = new Point(20, 80);
            lblGirisParola.Name = "lblGirisParola";
            lblGirisParola.Size = new Size(43, 15);
            lblGirisParola.TabIndex = 2;
            lblGirisParola.Text = "Parola:";
            // 
            // txtGirisParola
            // 
            txtGirisParola.Location = new Point(20, 100);
            txtGirisParola.Name = "txtGirisParola";
            txtGirisParola.Size = new Size(304, 23);
            txtGirisParola.TabIndex = 3;
            txtGirisParola.UseSystemPasswordChar = true;
            // 
            // btnGirisYap
            // 
            btnGirisYap.BackColor = Color.FromArgb(31, 78, 121);
            btnGirisYap.FlatStyle = FlatStyle.Flat;
            btnGirisYap.ForeColor = Color.White;
            btnGirisYap.Location = new Point(20, 146);
            btnGirisYap.Name = "btnGirisYap";
            btnGirisYap.Size = new Size(304, 36);
            btnGirisYap.TabIndex = 4;
            btnGirisYap.Text = "Giriş Yap";
            btnGirisYap.UseVisualStyleBackColor = false;
            btnGirisYap.Click += btnGirisYap_Click;
            // 
            // tabKayit
            // 
            tabKayit.Controls.Add(lblKayitKullaniciAdi);
            tabKayit.Controls.Add(txtKayitKullaniciAdi);
            tabKayit.Controls.Add(lblKayitParola);
            tabKayit.Controls.Add(txtKayitParola);
            tabKayit.Controls.Add(lblKayitParolaTekrar);
            tabKayit.Controls.Add(txtKayitParolaTekrar);
            tabKayit.Controls.Add(btnKayitOl);
            tabKayit.Location = new Point(4, 24);
            tabKayit.Name = "tabKayit";
            tabKayit.Padding = new Padding(3);
            tabKayit.Size = new Size(344, 242);
            tabKayit.TabIndex = 1;
            tabKayit.Text = "Kayıt Ol";
            tabKayit.UseVisualStyleBackColor = true;
            // 
            // lblKayitKullaniciAdi
            // 
            lblKayitKullaniciAdi.AutoSize = true;
            lblKayitKullaniciAdi.Location = new Point(20, 16);
            lblKayitKullaniciAdi.Name = "lblKayitKullaniciAdi";
            lblKayitKullaniciAdi.Size = new Size(266, 15);
            lblKayitKullaniciAdi.TabIndex = 0;
            lblKayitKullaniciAdi.Text = "Kullanıcı adı (3-20 harf, rakam veya alt çizgi):";
            // 
            // txtKayitKullaniciAdi
            // 
            txtKayitKullaniciAdi.Location = new Point(20, 36);
            txtKayitKullaniciAdi.MaxLength = 20;
            txtKayitKullaniciAdi.Name = "txtKayitKullaniciAdi";
            txtKayitKullaniciAdi.Size = new Size(304, 23);
            txtKayitKullaniciAdi.TabIndex = 1;
            // 
            // lblKayitParola
            // 
            lblKayitParola.AutoSize = true;
            lblKayitParola.Location = new Point(20, 68);
            lblKayitParola.Name = "lblKayitParola";
            lblKayitParola.Size = new Size(143, 15);
            lblKayitParola.TabIndex = 2;
            lblKayitParola.Text = "Parola (en az 6 karakter):";
            // 
            // txtKayitParola
            // 
            txtKayitParola.Location = new Point(20, 88);
            txtKayitParola.Name = "txtKayitParola";
            txtKayitParola.Size = new Size(304, 23);
            txtKayitParola.TabIndex = 3;
            txtKayitParola.UseSystemPasswordChar = true;
            // 
            // lblKayitParolaTekrar
            // 
            lblKayitParolaTekrar.AutoSize = true;
            lblKayitParolaTekrar.Location = new Point(20, 120);
            lblKayitParolaTekrar.Name = "lblKayitParolaTekrar";
            lblKayitParolaTekrar.Size = new Size(87, 15);
            lblKayitParolaTekrar.TabIndex = 4;
            lblKayitParolaTekrar.Text = "Parola (tekrar):";
            // 
            // txtKayitParolaTekrar
            // 
            txtKayitParolaTekrar.Location = new Point(20, 140);
            txtKayitParolaTekrar.Name = "txtKayitParolaTekrar";
            txtKayitParolaTekrar.Size = new Size(304, 23);
            txtKayitParolaTekrar.TabIndex = 5;
            txtKayitParolaTekrar.UseSystemPasswordChar = true;
            // 
            // btnKayitOl
            // 
            btnKayitOl.BackColor = Color.FromArgb(31, 78, 121);
            btnKayitOl.FlatStyle = FlatStyle.Flat;
            btnKayitOl.ForeColor = Color.White;
            btnKayitOl.Location = new Point(20, 184);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(304, 36);
            btnKayitOl.TabIndex = 6;
            btnKayitOl.Text = "Kayıt Ol";
            btnKayitOl.UseVisualStyleBackColor = false;
            btnKayitOl.Click += btnKayitOl_Click;
            // 
            // GirisFormu
            // 
            AcceptButton = btnGirisYap;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 371);
            Controls.Add(tabGirisKayit);
            Controls.Add(pnlBaslik);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "GirisFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Matematik Yarışı - Giriş";
            pnlBaslik.ResumeLayout(false);
            tabGirisKayit.ResumeLayout(false);
            tabGiris.ResumeLayout(false);
            tabGiris.PerformLayout();
            tabKayit.ResumeLayout(false);
            tabKayit.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBaslik;
        private Label lblBaslik;
        private TabControl tabGirisKayit;
        private TabPage tabGiris;
        private Label lblGirisKullaniciAdi;
        private TextBox txtGirisKullaniciAdi;
        private Label lblGirisParola;
        private TextBox txtGirisParola;
        private Button btnGirisYap;
        private TabPage tabKayit;
        private Label lblKayitKullaniciAdi;
        private TextBox txtKayitKullaniciAdi;
        private Label lblKayitParola;
        private TextBox txtKayitParola;
        private Label lblKayitParolaTekrar;
        private TextBox txtKayitParolaTekrar;
        private Button btnKayitOl;
    }
}
