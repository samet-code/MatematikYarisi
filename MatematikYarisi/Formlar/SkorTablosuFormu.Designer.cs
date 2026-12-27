namespace MatematikYarisi
{
    partial class SkorTablosuFormu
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
            lblSeviyeFiltre = new Label();
            cmbSeviyeFiltre = new ComboBox();
            chkSadeceBenim = new CheckBox();
            dgvSkorlar = new DataGridView();
            colSira = new DataGridViewTextBoxColumn();
            colOyuncu = new DataGridViewTextBoxColumn();
            colSeviye = new DataGridViewTextBoxColumn();
            colPuan = new DataGridViewTextBoxColumn();
            colDogru = new DataGridViewTextBoxColumn();
            colYanlis = new DataGridViewTextBoxColumn();
            colTarih = new DataGridViewTextBoxColumn();
            lblDurum = new Label();
            btnKapat = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSkorlar).BeginInit();
            SuspendLayout();
            // 
            // lblSeviyeFiltre
            // 
            lblSeviyeFiltre.AutoSize = true;
            lblSeviyeFiltre.Location = new Point(16, 20);
            lblSeviyeFiltre.Name = "lblSeviyeFiltre";
            lblSeviyeFiltre.Size = new Size(43, 15);
            lblSeviyeFiltre.TabIndex = 0;
            lblSeviyeFiltre.Text = "Seviye:";
            // 
            // cmbSeviyeFiltre
            // 
            cmbSeviyeFiltre.DisplayMember = "Ad";
            cmbSeviyeFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSeviyeFiltre.FormattingEnabled = true;
            cmbSeviyeFiltre.Location = new Point(68, 16);
            cmbSeviyeFiltre.Name = "cmbSeviyeFiltre";
            cmbSeviyeFiltre.Size = new Size(260, 23);
            cmbSeviyeFiltre.TabIndex = 1;
            cmbSeviyeFiltre.SelectedIndexChanged += cmbSeviyeFiltre_SelectedIndexChanged;
            // 
            // chkSadeceBenim
            // 
            chkSadeceBenim.AutoSize = true;
            chkSadeceBenim.Location = new Point(348, 18);
            chkSadeceBenim.Name = "chkSadeceBenim";
            chkSadeceBenim.Size = new Size(147, 19);
            chkSadeceBenim.TabIndex = 2;
            chkSadeceBenim.Text = "Sadece benim skorlarım";
            chkSadeceBenim.UseVisualStyleBackColor = true;
            chkSadeceBenim.CheckedChanged += chkSadeceBenim_CheckedChanged;
            // 
            // dgvSkorlar
            // 
            dgvSkorlar.AllowUserToAddRows = false;
            dgvSkorlar.AllowUserToDeleteRows = false;
            dgvSkorlar.AllowUserToResizeRows = false;
            dgvSkorlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSkorlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSkorlar.BackgroundColor = Color.White;
            dgvSkorlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSkorlar.Columns.AddRange(new DataGridViewColumn[] { colSira, colOyuncu, colSeviye, colPuan, colDogru, colYanlis, colTarih });
            dgvSkorlar.Location = new Point(16, 52);
            dgvSkorlar.MultiSelect = false;
            dgvSkorlar.Name = "dgvSkorlar";
            dgvSkorlar.ReadOnly = true;
            dgvSkorlar.RowHeadersVisible = false;
            dgvSkorlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSkorlar.Size = new Size(712, 330);
            dgvSkorlar.TabIndex = 3;
            // 
            // colSira
            // 
            colSira.FillWeight = 40F;
            colSira.HeaderText = "Sıra";
            colSira.Name = "colSira";
            colSira.ReadOnly = true;
            // 
            // colOyuncu
            // 
            colOyuncu.FillWeight = 120F;
            colOyuncu.HeaderText = "Oyuncu";
            colOyuncu.Name = "colOyuncu";
            colOyuncu.ReadOnly = true;
            // 
            // colSeviye
            // 
            colSeviye.FillWeight = 190F;
            colSeviye.HeaderText = "Seviye";
            colSeviye.Name = "colSeviye";
            colSeviye.ReadOnly = true;
            // 
            // colPuan
            // 
            colPuan.FillWeight = 55F;
            colPuan.HeaderText = "Puan";
            colPuan.Name = "colPuan";
            colPuan.ReadOnly = true;
            // 
            // colDogru
            // 
            colDogru.FillWeight = 55F;
            colDogru.HeaderText = "Doğru";
            colDogru.Name = "colDogru";
            colDogru.ReadOnly = true;
            // 
            // colYanlis
            // 
            colYanlis.FillWeight = 55F;
            colYanlis.HeaderText = "Yanlış";
            colYanlis.Name = "colYanlis";
            colYanlis.ReadOnly = true;
            // 
            // colTarih
            // 
            dataGridViewCellStyle1.Format = "dd.MM.yyyy HH:mm";
            colTarih.DefaultCellStyle = dataGridViewCellStyle1;
            colTarih.FillWeight = 115F;
            colTarih.HeaderText = "Tarih";
            colTarih.Name = "colTarih";
            colTarih.ReadOnly = true;
            // 
            // lblDurum
            // 
            lblDurum.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(16, 404);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(0, 15);
            lblDurum.TabIndex = 4;
            // 
            // btnKapat
            // 
            btnKapat.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnKapat.DialogResult = DialogResult.Cancel;
            btnKapat.Location = new Point(628, 396);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(100, 30);
            btnKapat.TabIndex = 5;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            // 
            // SkorTablosuFormu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnKapat;
            ClientSize = new Size(744, 441);
            Controls.Add(lblSeviyeFiltre);
            Controls.Add(cmbSeviyeFiltre);
            Controls.Add(chkSadeceBenim);
            Controls.Add(dgvSkorlar);
            Controls.Add(lblDurum);
            Controls.Add(btnKapat);
            MinimumSize = new Size(600, 320);
            Name = "SkorTablosuFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Matematik Yarışı - Skor Tablosu";
            Load += SkorTablosuFormu_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSkorlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSeviyeFiltre;
        private ComboBox cmbSeviyeFiltre;
        private CheckBox chkSadeceBenim;
        private DataGridView dgvSkorlar;
        private DataGridViewTextBoxColumn colSira;
        private DataGridViewTextBoxColumn colOyuncu;
        private DataGridViewTextBoxColumn colSeviye;
        private DataGridViewTextBoxColumn colPuan;
        private DataGridViewTextBoxColumn colDogru;
        private DataGridViewTextBoxColumn colYanlis;
        private DataGridViewTextBoxColumn colTarih;
        private Label lblDurum;
        private Button btnKapat;
    }
}
