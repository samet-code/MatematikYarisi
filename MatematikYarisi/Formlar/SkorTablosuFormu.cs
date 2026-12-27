using Microsoft.Data.Sqlite;

namespace MatematikYarisi
{
    public partial class SkorTablosuFormu : Form
    {
        private readonly Kullanici kullanici;

        public SkorTablosuFormu(Kullanici kullanici)
        {
            InitializeComponent();
            this.kullanici = kullanici;
        }

        private void SkorTablosuFormu_Load(object sender, EventArgs e)
        {
            // Id = 0, sorguda "seviye filtresi yok" anlamına gelir.
            cmbSeviyeFiltre.Items.Add(new Seviye { Id = 0, Ad = "Tüm seviyeler" });
            try
            {
                foreach (Seviye seviye in Veritabani.SeviyeleriGetir())
                    cmbSeviyeFiltre.Items.Add(seviye);
            }
            catch (SqliteException ex)
            {
                Mesaj.Hata("Seviyeler okunamadı.\n\nAyrıntı: " + ex.Message);
            }
            cmbSeviyeFiltre.SelectedIndex = 0;
        }

        private void cmbSeviyeFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            SkorlariListele();
        }

        private void chkSadeceBenim_CheckedChanged(object sender, EventArgs e)
        {
            SkorlariListele();
        }

        private void SkorlariListele()
        {
            int seviyeId = ((Seviye)cmbSeviyeFiltre.SelectedItem).Id;
            int kullaniciId = chkSadeceBenim.Checked ? kullanici.Id : 0;

            dgvSkorlar.Rows.Clear();
            try
            {
                int sira = 1;
                foreach (OyunSonucu skor in Veritabani.SkorlariGetir(seviyeId, kullaniciId))
                {
                    dgvSkorlar.Rows.Add(sira, skor.KullaniciAdi, skor.SeviyeAdi, skor.Puan,
                                        skor.DogruSayisi, skor.YanlisSayisi, skor.Tarih);
                    sira++;
                }
                lblDurum.Text = dgvSkorlar.Rows.Count == 0
                    ? "Gösterilecek oyun kaydı yok."
                    : dgvSkorlar.Rows.Count + " oyun listelendi.";
            }
            catch (SqliteException ex)
            {
                lblDurum.Text = "Skorlar okunamadı.";
                Mesaj.Hata("Skorlar okunamadı.\n\nAyrıntı: " + ex.Message);
            }
        }
    }
}
