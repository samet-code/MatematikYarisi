namespace MatematikYarisi
{
    partial class OyunFormu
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
            components = new System.ComponentModel.Container();
            pnlUst = new Panel();
            lblOyuncu = new Label();
            lblSeviye = new Label();
            lblKalanSure = new Label();
            lblPuan = new Label();
            pnlOyun = new Panel();
            lblSoruNo = new Label();
            lblSoru = new Label();
            lblCevap = new Label();
            txtCevap = new TextBox();
            btnCevapla = new Button();
            lblGeriBildirim = new Label();
            pnlSonuc = new Panel();
            lblSonucBaslik = new Label();
            lblSonucPuan = new Label();
            lblSonucDetay = new Label();
            lblOzetDosyasi = new Label();
            btnAnaMenuyeDon = new Button();
            tmrSure = new System.Windows.Forms.Timer(components);
            pnlUst.SuspendLayout();
            pnlOyun.SuspendLayout();
            pnlSonuc.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BackColor = Color.FromArgb(31, 78, 121);
            pnlUst.Controls.Add(lblOyuncu);
            pnlUst.Controls.Add(lblSeviye);
            pnlUst.Controls.Add(lblKalanSure);
            pnlUst.Controls.Add(lblPuan);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(544, 76);
            pnlUst.TabIndex = 0;
            // 
            // lblOyuncu
            // 
            lblOyuncu.AutoSize = true;
            lblOyuncu.Font = new Font("Segoe UI", 10F);
            lblOyuncu.ForeColor = Color.White;
            lblOyuncu.Location = new Point(16, 14);
            lblOyuncu.Name = "lblOyuncu";
            lblOyuncu.Size = new Size(59, 19);
            lblOyuncu.TabIndex = 0;
            lblOyuncu.Text = "Oyuncu:";
            // 
            // lblSeviye
            // 
            lblSeviye.AutoSize = true;
            lblSeviye.Font = new Font("Segoe UI", 10F);
            lblSeviye.ForeColor = Color.White;
            lblSeviye.Location = new Point(16, 42);
            lblSeviye.Name = "lblSeviye";
            lblSeviye.Size = new Size(48, 19);
            lblSeviye.TabIndex = 1;
            lblSeviye.Text = "Seviye";
            // 
            // lblKalanSure
            // 
            lblKalanSure.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblKalanSure.ForeColor = Color.White;
            lblKalanSure.Location = new Point(344, 8);
            lblKalanSure.Name = "lblKalanSure";
            lblKalanSure.Size = new Size(184, 30);
            lblKalanSure.TabIndex = 2;
            lblKalanSure.Text = "Süre:";
            lblKalanSure.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPuan
            // 
            lblPuan.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPuan.ForeColor = Color.White;
            lblPuan.Location = new Point(344, 38);
            lblPuan.Name = "lblPuan";
            lblPuan.Size = new Size(184, 28);
            lblPuan.TabIndex = 3;
            lblPuan.Text = "Puan:";
            lblPuan.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlOyun
            // 
            pnlOyun.Controls.Add(lblSoruNo);
            pnlOyun.Controls.Add(lblSoru);
            pnlOyun.Controls.Add(lblCevap);
            pnlOyun.Controls.Add(txtCevap);
            pnlOyun.Controls.Add(btnCevapla);
            pnlOyun.Controls.Add(lblGeriBildirim);
            pnlOyun.Dock = DockStyle.Fill;
            pnlOyun.Location = new Point(0, 76);
            pnlOyun.Name = "pnlOyun";
            pnlOyun.Size = new Size(544, 315);
            pnlOyun.TabIndex = 1;
            // 
            // lblSoruNo
            // 
            lblSoruNo.AutoSize = true;
            lblSoruNo.Location = new Point(16, 16);
            lblSoruNo.Name = "lblSoruNo";
            lblSoruNo.Size = new Size(31, 15);
            lblSoruNo.TabIndex = 0;
            lblSoruNo.Text = "Soru";
            // 
            // lblSoru
            // 
            lblSoru.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            lblSoru.Location = new Point(16, 44);
            lblSoru.Name = "lblSoru";
            lblSoru.Size = new Size(512, 90);
            lblSoru.TabIndex = 1;
            lblSoru.Text = "0 + 0 = ?";
            lblSoru.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCevap
            // 
            lblCevap.AutoSize = true;
            lblCevap.Font = new Font("Segoe UI", 12F);
            lblCevap.Location = new Point(98, 158);
            lblCevap.Name = "lblCevap";
            lblCevap.Size = new Size(69, 21);
            lblCevap.TabIndex = 2;
            lblCevap.Text = "Cevabın:";
            // 
            // txtCevap
            // 
            txtCevap.Font = new Font("Segoe UI", 16F);
            txtCevap.Location = new Point(182, 150);
            txtCevap.MaxLength = 10;
            txtCevap.Name = "txtCevap";
            txtCevap.Size = new Size(140, 36);
            txtCevap.TabIndex = 3;
            txtCevap.TextAlign = HorizontalAlignment.Center;
            // 
            // btnCevapla
            // 
            btnCevapla.BackColor = Color.FromArgb(31, 78, 121);
            btnCevapla.FlatStyle = FlatStyle.Flat;
            btnCevapla.Font = new Font("Segoe UI", 11F);
            btnCevapla.ForeColor = Color.White;
            btnCevapla.Location = new Point(336, 150);
            btnCevapla.Name = "btnCevapla";
            btnCevapla.Size = new Size(110, 36);
            btnCevapla.TabIndex = 4;
            btnCevapla.Text = "Cevapla";
            btnCevapla.UseVisualStyleBackColor = false;
            btnCevapla.Click += btnCevapla_Click;
            // 
            // lblGeriBildirim
            // 
            lblGeriBildirim.Font = new Font("Segoe UI", 12F);
            lblGeriBildirim.Location = new Point(16, 208);
            lblGeriBildirim.Name = "lblGeriBildirim";
            lblGeriBildirim.Size = new Size(512, 50);
            lblGeriBildirim.TabIndex = 5;
            lblGeriBildirim.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlSonuc
            // 
            pnlSonuc.Controls.Add(lblSonucBaslik);
            pnlSonuc.Controls.Add(lblSonucPuan);
            pnlSonuc.Controls.Add(lblSonucDetay);
            pnlSonuc.Controls.Add(lblOzetDosyasi);
            pnlSonuc.Controls.Add(btnAnaMenuyeDon);
            pnlSonuc.Dock = DockStyle.Fill;
            pnlSonuc.Location = new Point(0, 76);
            pnlSonuc.Name = "pnlSonuc";
            pnlSonuc.Size = new Size(544, 315);
            pnlSonuc.TabIndex = 2;
            pnlSonuc.Visible = false;
            // 
            // lblSonucBaslik
            // 
            lblSonucBaslik.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblSonucBaslik.Location = new Point(16, 14);
            lblSonucBaslik.Name = "lblSonucBaslik";
            lblSonucBaslik.Size = new Size(512, 36);
            lblSonucBaslik.TabIndex = 0;
            lblSonucBaslik.Text = "Oyun bitti";
            lblSonucBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSonucPuan
            // 
            lblSonucPuan.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblSonucPuan.ForeColor = Color.FromArgb(31, 78, 121);
            lblSonucPuan.Location = new Point(16, 52);
            lblSonucPuan.Name = "lblSonucPuan";
            lblSonucPuan.Size = new Size(512, 56);
            lblSonucPuan.TabIndex = 1;
            lblSonucPuan.Text = "0 puan";
            lblSonucPuan.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSonucDetay
            // 
            lblSonucDetay.Font = new Font("Segoe UI", 11F);
            lblSonucDetay.Location = new Point(16, 112);
            lblSonucDetay.Name = "lblSonucDetay";
            lblSonucDetay.Size = new Size(512, 56);
            lblSonucDetay.TabIndex = 2;
            lblSonucDetay.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblOzetDosyasi
            // 
            lblOzetDosyasi.ForeColor = Color.DimGray;
            lblOzetDosyasi.Location = new Point(16, 176);
            lblOzetDosyasi.Name = "lblOzetDosyasi";
            lblOzetDosyasi.Size = new Size(512, 70);
            lblOzetDosyasi.TabIndex = 3;
            lblOzetDosyasi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAnaMenuyeDon
            // 
            btnAnaMenuyeDon.BackColor = Color.FromArgb(31, 78, 121);
            btnAnaMenuyeDon.FlatStyle = FlatStyle.Flat;
            btnAnaMenuyeDon.ForeColor = Color.White;
            btnAnaMenuyeDon.Location = new Point(172, 258);
            btnAnaMenuyeDon.Name = "btnAnaMenuyeDon";
            btnAnaMenuyeDon.Size = new Size(200, 38);
            btnAnaMenuyeDon.TabIndex = 4;
            btnAnaMenuyeDon.Text = "Ana Menüye Dön";
            btnAnaMenuyeDon.UseVisualStyleBackColor = false;
            btnAnaMenuyeDon.Click += btnAnaMenuyeDon_Click;
            // 
            // tmrSure
            // 
            tmrSure.Interval = 1000;
            tmrSure.Tick += tmrSure_Tick;
            // 
            // OyunFormu
            // 
            AcceptButton = btnCevapla;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(544, 391);
            Controls.Add(pnlOyun);
            Controls.Add(pnlSonuc);
            Controls.Add(pnlUst);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "OyunFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Matematik Yarışı - Oyun";
            FormClosing += OyunFormu_FormClosing;
            Load += OyunFormu_Load;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlOyun.ResumeLayout(false);
            pnlOyun.PerformLayout();
            pnlSonuc.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Label lblOyuncu;
        private Label lblSeviye;
        private Label lblKalanSure;
        private Label lblPuan;
        private Panel pnlOyun;
        private Label lblSoruNo;
        private Label lblSoru;
        private Label lblCevap;
        private TextBox txtCevap;
        private Button btnCevapla;
        private Label lblGeriBildirim;
        private Panel pnlSonuc;
        private Label lblSonucBaslik;
        private Label lblSonucPuan;
        private Label lblSonucDetay;
        private Label lblOzetDosyasi;
        private Button btnAnaMenuyeDon;
        private System.Windows.Forms.Timer tmrSure;
    }
}
