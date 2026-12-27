namespace MatematikYarisi
{
    partial class GrafikRaporFormu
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            rdbBenimPuanlarim = new RadioButton();
            rdbTumOyuncular = new RadioButton();
            pnlGrafik = new Panel();
            dgvRapor = new DataGridView();
            colSeviye = new DataGridViewTextBoxColumn();
            colOyunSayisi = new DataGridViewTextBoxColumn();
            colEnYuksek = new DataGridViewTextBoxColumn();
            colOrtalama = new DataGridViewTextBoxColumn();
            colDogru = new DataGridViewTextBoxColumn();
            colYanlis = new DataGridViewTextBoxColumn();
            lblDurum = new Label();
            btnKapat = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRapor).BeginInit();
            SuspendLayout();
            // 
            // rdbBenimPuanlarim
            // 
            rdbBenimPuanlarim.AutoSize = true;
            rdbBenimPuanlarim.Checked = true;
            rdbBenimPuanlarim.Location = new Point(16, 16);
            rdbBenimPuanlarim.Name = "rdbBenimPuanlarim";
            rdbBenimPuanlarim.Size = new Size(114, 19);
            rdbBenimPuanlarim.TabIndex = 0;
            rdbBenimPuanlarim.TabStop = true;
            rdbBenimPuanlarim.Text = "Benim puanlarım";
            rdbBenimPuanlarim.UseVisualStyleBackColor = true;
            rdbBenimPuanlarim.CheckedChanged += rdbBenimPuanlarim_CheckedChanged;
            // 
            // rdbTumOyuncular
            // 
            rdbTumOyuncular.AutoSize = true;
            rdbTumOyuncular.Location = new Point(156, 16);
            rdbTumOyuncular.Name = "rdbTumOyuncular";
            rdbTumOyuncular.Size = new Size(102, 19);
            rdbTumOyuncular.TabIndex = 1;
            rdbTumOyuncular.Text = "Tüm oyuncular";
            rdbTumOyuncular.UseVisualStyleBackColor = true;
            // 
            // pnlGrafik
            // 
            pnlGrafik.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGrafik.BorderStyle = BorderStyle.FixedSingle;
            pnlGrafik.Location = new Point(16, 48);
            pnlGrafik.Name = "pnlGrafik";
            pnlGrafik.Size = new Size(712, 320);
            pnlGrafik.TabIndex = 2;
            // 
            // dgvRapor
            // 
            dgvRapor.AllowUserToAddRows = false;
            dgvRapor.AllowUserToDeleteRows = false;
            dgvRapor.AllowUserToResizeRows = false;
            dgvRapor.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRapor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRapor.BackgroundColor = Color.White;
            dgvRapor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRapor.Columns.AddRange(new DataGridViewColumn[] { colSeviye, colOyunSayisi, colEnYuksek, colOrtalama, colDogru, colYanlis });
            dgvRapor.Location = new Point(16, 380);
            dgvRapor.MultiSelect = false;
            dgvRapor.Name = "dgvRapor";
            dgvRapor.ReadOnly = true;
            dgvRapor.RowHeadersVisible = false;
            dgvRapor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRapor.Size = new Size(712, 90);
            dgvRapor.TabIndex = 3;
            // 
            // colSeviye
            // 
            colSeviye.FillWeight = 190F;
            colSeviye.HeaderText = "Seviye";
            colSeviye.Name = "colSeviye";
            colSeviye.ReadOnly = true;
            // 
            // colOyunSayisi
            // 
            colOyunSayisi.FillWeight = 80F;
            colOyunSayisi.HeaderText = "Oyun Sayısı";
            colOyunSayisi.Name = "colOyunSayisi";
            colOyunSayisi.ReadOnly = true;
            // 
            // colEnYuksek
            // 
            colEnYuksek.FillWeight = 100F;
            colEnYuksek.HeaderText = "En Yüksek Puan";
            colEnYuksek.Name = "colEnYuksek";
            colEnYuksek.ReadOnly = true;
            // 
            // colOrtalama
            // 
            dataGridViewCellStyle1.Format = "0.#";
            colOrtalama.DefaultCellStyle = dataGridViewCellStyle1;
            colOrtalama.FillWeight = 100F;
            colOrtalama.HeaderText = "Ortalama Puan";
            colOrtalama.Name = "colOrtalama";
            colOrtalama.ReadOnly = true;
            // 
            // colDogru
            // 
            colDogru.FillWeight = 80F;
            colDogru.HeaderText = "Toplam Doğru";
            colDogru.Name = "colDogru";
            colDogru.ReadOnly = true;
            // 
            // colYanlis
            // 
            colYanlis.FillWeight = 80F;
            colYanlis.HeaderText = "Toplam Yanlış";
            colYanlis.Name = "colYanlis";
            colYanlis.ReadOnly = true;
            // 
            // lblDurum
            // 
            lblDurum.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(16, 490);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(0, 15);
            lblDurum.TabIndex = 4;
            // 
            // btnKapat
            // 
            btnKapat.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnKapat.DialogResult = DialogResult.Cancel;
            btnKapat.Location = new Point(628, 482);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(100, 30);
            btnKapat.TabIndex = 5;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            // 
            // GrafikRaporFormu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnKapat;
            ClientSize = new Size(744, 527);
            Controls.Add(rdbBenimPuanlarim);
            Controls.Add(rdbTumOyuncular);
            Controls.Add(pnlGrafik);
            Controls.Add(dgvRapor);
            Controls.Add(lblDurum);
            Controls.Add(btnKapat);
            MinimumSize = new Size(640, 480);
            Name = "GrafikRaporFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Matematik Yarışı - Grafik/Rapor";
            Load += GrafikRaporFormu_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRapor).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton rdbBenimPuanlarim;
        private RadioButton rdbTumOyuncular;
        private Panel pnlGrafik;
        private DataGridView dgvRapor;
        private DataGridViewTextBoxColumn colSeviye;
        private DataGridViewTextBoxColumn colOyunSayisi;
        private DataGridViewTextBoxColumn colEnYuksek;
        private DataGridViewTextBoxColumn colOrtalama;
        private DataGridViewTextBoxColumn colDogru;
        private DataGridViewTextBoxColumn colYanlis;
        private Label lblDurum;
        private Button btnKapat;
    }
}
