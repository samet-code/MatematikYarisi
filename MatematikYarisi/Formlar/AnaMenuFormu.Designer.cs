namespace MatematikYarisi
{
    partial class AnaMenuFormu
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
            menuAna = new MenuStrip();
            mnuOyun = new ToolStripMenuItem();
            mnuSkorTablosu = new ToolStripMenuItem();
            mnuGrafikRapor = new ToolStripMenuItem();
            mnuCikis = new ToolStripMenuItem();
            mnuOturumuKapat = new ToolStripMenuItem();
            mnuProgramiKapat = new ToolStripMenuItem();
            pnlBaslik = new Panel();
            lblBaslik = new Label();
            lblHosGeldin = new Label();
            grpYeniOyun = new GroupBox();
            lblSeviyeSec = new Label();
            cmbSeviye = new ComboBox();
            lblSeviyeBilgi = new Label();
            btnOyunuBaslat = new Button();
            lblSonOyun = new Label();
            menuAna.SuspendLayout();
            pnlBaslik.SuspendLayout();
            grpYeniOyun.SuspendLayout();
            SuspendLayout();
            // 
            // menuAna
            // 
            menuAna.Items.AddRange(new ToolStripItem[] { mnuOyun, mnuSkorTablosu, mnuGrafikRapor, mnuCikis });
            menuAna.Location = new Point(0, 0);
            menuAna.Name = "menuAna";
            menuAna.Size = new Size(524, 24);
            menuAna.TabIndex = 0;
            menuAna.Text = "Ana menü";
            // 
            // mnuOyun
            // 
            mnuOyun.Name = "mnuOyun";
            mnuOyun.Size = new Size(48, 20);
            mnuOyun.Text = "&Oyun";
            mnuOyun.Click += mnuOyun_Click;
            // 
            // mnuSkorTablosu
            // 
            mnuSkorTablosu.Name = "mnuSkorTablosu";
            mnuSkorTablosu.Size = new Size(86, 20);
            mnuSkorTablosu.Text = "&Skor Tablosu";
            mnuSkorTablosu.Click += mnuSkorTablosu_Click;
            // 
            // mnuGrafikRapor
            // 
            mnuGrafikRapor.Name = "mnuGrafikRapor";
            mnuGrafikRapor.Size = new Size(87, 20);
            mnuGrafikRapor.Text = "&Grafik/Rapor";
            mnuGrafikRapor.Click += mnuGrafikRapor_Click;
            // 
            // mnuCikis
            // 
            mnuCikis.DropDownItems.AddRange(new ToolStripItem[] { mnuOturumuKapat, mnuProgramiKapat });
            mnuCikis.Name = "mnuCikis";
            mnuCikis.Size = new Size(44, 20);
            mnuCikis.Text = "&Çıkış";
            // 
            // mnuOturumuKapat
            // 
            mnuOturumuKapat.Name = "mnuOturumuKapat";
            mnuOturumuKapat.Size = new Size(180, 22);
            mnuOturumuKapat.Text = "Oturumu Kapat";
            mnuOturumuKapat.Click += mnuOturumuKapat_Click;
            // 
            // mnuProgramiKapat
            // 
            mnuProgramiKapat.Name = "mnuProgramiKapat";
            mnuProgramiKapat.Size = new Size(180, 22);
            mnuProgramiKapat.Text = "Programı Kapat";
            mnuProgramiKapat.Click += mnuProgramiKapat_Click;
            // 
            // pnlBaslik
            // 
            pnlBaslik.BackColor = Color.FromArgb(31, 78, 121);
            pnlBaslik.Controls.Add(lblBaslik);
            pnlBaslik.Controls.Add(lblHosGeldin);
            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Location = new Point(0, 24);
            pnlBaslik.Name = "pnlBaslik";
            pnlBaslik.Size = new Size(524, 84);
            pnlBaslik.TabIndex = 1;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(12, 10);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(211, 32);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Matematik Yarışı";
            // 
            // lblHosGeldin
            // 
            lblHosGeldin.AutoSize = true;
            lblHosGeldin.Font = new Font("Segoe UI", 10F);
            lblHosGeldin.ForeColor = Color.White;
            lblHosGeldin.Location = new Point(16, 50);
            lblHosGeldin.Name = "lblHosGeldin";
            lblHosGeldin.Size = new Size(79, 19);
            lblHosGeldin.TabIndex = 1;
            lblHosGeldin.Text = "Hoş geldin!";
            // 
            // grpYeniOyun
            // 
            grpYeniOyun.Controls.Add(lblSeviyeSec);
            grpYeniOyun.Controls.Add(cmbSeviye);
            grpYeniOyun.Controls.Add(lblSeviyeBilgi);
            grpYeniOyun.Controls.Add(btnOyunuBaslat);
            grpYeniOyun.Location = new Point(16, 124);
            grpYeniOyun.Name = "grpYeniOyun";
            grpYeniOyun.Size = new Size(492, 184);
            grpYeniOyun.TabIndex = 2;
            grpYeniOyun.TabStop = false;
            grpYeniOyun.Text = "Yeni Oyun";
            // 
            // lblSeviyeSec
            // 
            lblSeviyeSec.AutoSize = true;
            lblSeviyeSec.Location = new Point(16, 28);
            lblSeviyeSec.Name = "lblSeviyeSec";
            lblSeviyeSec.Size = new Size(43, 15);
            lblSeviyeSec.TabIndex = 0;
            lblSeviyeSec.Text = "Seviye:";
            // 
            // cmbSeviye
            // 
            cmbSeviye.DisplayMember = "Ad";
            cmbSeviye.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSeviye.FormattingEnabled = true;
            cmbSeviye.Location = new Point(16, 48);
            cmbSeviye.Name = "cmbSeviye";
            cmbSeviye.Size = new Size(460, 23);
            cmbSeviye.TabIndex = 1;
            cmbSeviye.SelectedIndexChanged += cmbSeviye_SelectedIndexChanged;
            // 
            // lblSeviyeBilgi
            // 
            lblSeviyeBilgi.Location = new Point(16, 82);
            lblSeviyeBilgi.Name = "lblSeviyeBilgi";
            lblSeviyeBilgi.Size = new Size(460, 38);
            lblSeviyeBilgi.TabIndex = 2;
            // 
            // btnOyunuBaslat
            // 
            btnOyunuBaslat.BackColor = Color.FromArgb(31, 78, 121);
            btnOyunuBaslat.FlatStyle = FlatStyle.Flat;
            btnOyunuBaslat.ForeColor = Color.White;
            btnOyunuBaslat.Location = new Point(16, 130);
            btnOyunuBaslat.Name = "btnOyunuBaslat";
            btnOyunuBaslat.Size = new Size(460, 38);
            btnOyunuBaslat.TabIndex = 3;
            btnOyunuBaslat.Text = "Oyunu Başlat";
            btnOyunuBaslat.UseVisualStyleBackColor = false;
            btnOyunuBaslat.Click += btnOyunuBaslat_Click;
            // 
            // lblSonOyun
            // 
            lblSonOyun.Location = new Point(16, 320);
            lblSonOyun.Name = "lblSonOyun";
            lblSonOyun.Size = new Size(492, 38);
            lblSonOyun.TabIndex = 3;
            lblSonOyun.Text = "Bu oturumda henüz oyun oynamadın.";
            // 
            // AnaMenuFormu
            // 
            AcceptButton = btnOyunuBaslat;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 371);
            Controls.Add(lblSonOyun);
            Controls.Add(grpYeniOyun);
            Controls.Add(pnlBaslik);
            Controls.Add(menuAna);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuAna;
            MaximizeBox = false;
            Name = "AnaMenuFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Matematik Yarışı - Ana Menü";
            Load += AnaMenuFormu_Load;
            menuAna.ResumeLayout(false);
            menuAna.PerformLayout();
            pnlBaslik.ResumeLayout(false);
            pnlBaslik.PerformLayout();
            grpYeniOyun.ResumeLayout(false);
            grpYeniOyun.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuAna;
        private ToolStripMenuItem mnuOyun;
        private ToolStripMenuItem mnuSkorTablosu;
        private ToolStripMenuItem mnuGrafikRapor;
        private ToolStripMenuItem mnuCikis;
        private ToolStripMenuItem mnuOturumuKapat;
        private ToolStripMenuItem mnuProgramiKapat;
        private Panel pnlBaslik;
        private Label lblBaslik;
        private Label lblHosGeldin;
        private GroupBox grpYeniOyun;
        private Label lblSeviyeSec;
        private ComboBox cmbSeviye;
        private Label lblSeviyeBilgi;
        private Button btnOyunuBaslat;
        private Label lblSonOyun;
    }
}
