using Microsoft.Data.Sqlite;

namespace MatematikYarisi
{
    public partial class AnaMenuFormu : Form
    {
        private readonly Kullanici kullanici;
        private int acikSeviye;

        // Giriş formu, menü kapandığında programı mı kapatacağına
        // yoksa giriş ekranına mı döneceğine buna bakarak karar verir.
        public bool OturumKapatildi { get; private set; }

        public AnaMenuFormu(Kullanici kullanici)
        {
            InitializeComponent();
            this.kullanici = kullanici;
            lblHosGeldin.Text = "Hoş geldin, " + kullanici.KullaniciAdi + "!";
        }

        private void AnaMenuFormu_Load(object sender, EventArgs e)
        {
            try
            {
                acikSeviye = Veritabani.AcikSeviyeGetir(kullanici.Id);
                foreach (Seviye seviye in Veritabani.SeviyeleriGetir())
                    cmbSeviye.Items.Add(seviye);
                cmbSeviye.SelectedIndex = 0;
            }
            catch (SqliteException ex)
            {
                Mesaj.Hata("Seviye bilgileri okunamadı, oyun başlatılamaz.\n\nAyrıntı: " + ex.Message);
                btnOyunuBaslat.Enabled = false;
                mnuOyun.Enabled = false;
            }
        }

        private void cmbSeviye_SelectedIndexChanged(object sender, EventArgs e)
        {
            SeviyeBilgisiniGoster();
        }

        private void SeviyeBilgisiniGoster()
        {
            var seviye = (Seviye)cmbSeviye.SelectedItem;
            lblSeviyeBilgi.Text = $"Süre: {seviye.SureSaniye} sn   |   Doğru cevap: {seviye.SoruPuani} puan   |   Geçme puanı: {seviye.GecmePuani}";

            if (seviye.Id > acikSeviye)
                lblSeviyeBilgi.Text += "\nBu seviye kilitli. Önce bir önceki seviyeyi geçmelisin.";
        }

        private void btnOyunuBaslat_Click(object sender, EventArgs e)
        {
            OyunuBaslat();
        }

        private void mnuOyun_Click(object sender, EventArgs e)
        {
            OyunuBaslat();
        }

        private void OyunuBaslat()
        {
            var seviye = (Seviye)cmbSeviye.SelectedItem;
            if (seviye.Id > acikSeviye)
            {
                Mesaj.Uyari("Bu seviye kilitli. Önce bir önceki seviyeyi geçmelisin.");
                return;
            }

            List<Soru> sorular = SorulariHazirla(seviye);
            if (sorular == null)
                return;

            using (var oyunFormu = new OyunFormu(kullanici, seviye, sorular))
            {
                oyunFormu.ShowDialog();
                if (oyunFormu.Sonuc != null)
                    SonOyunuGoster(oyunFormu.Sonuc);
            }
        }

        // Dosya okunamazsa ya da yeterli soru yoksa mesaj gösterir ve null döndürür.
        private List<Soru> SorulariHazirla(Seviye seviye)
        {
            var hataliSatirlar = new List<string>();
            List<Soru> sorular;

            try
            {
                sorular = SoruDosyasi.SorulariOku(seviye.Id, hataliSatirlar);
            }
            catch (Exception ex) when (ex is FileNotFoundException || ex is DirectoryNotFoundException)
            {
                Mesaj.Hata("Soru dosyası bulunamadı.\n\nDosya şu konumda olmalı:\n" + SoruDosyasi.DosyaYolu);
                return null;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Mesaj.Hata("Soru dosyası okunamadı.\n\nAyrıntı: " + ex.Message);
                return null;
            }

            if (hataliSatirlar.Count > 0)
            {
                Mesaj.Uyari("Soru dosyasında " + hataliSatirlar.Count + " hatalı satır var, bu satırlar kullanılmayacak:\n\n" +
                            string.Join("\n", hataliSatirlar.Take(10)));
            }

            if (sorular.Count < OyunFormu.SoruSayisi)
            {
                Mesaj.Uyari($"Soru dosyasında bu seviye için en az {OyunFormu.SoruSayisi} geçerli soru olmalı. Bulunan: {sorular.Count}");
                return null;
            }

            return sorular;
        }

        private void SonOyunuGoster(OyunSonucu sonuc)
        {
            lblSonOyun.Text = $"Son oyun: {sonuc.SeviyeAdi}\n{sonuc.Puan} puan, {sonuc.DogruSayisi} doğru, {sonuc.YanlisSayisi} yanlış";

            int oncekiAcikSeviye = acikSeviye;
            try
            {
                acikSeviye = Veritabani.AcikSeviyeGetir(kullanici.Id);
            }
            catch (SqliteException ex)
            {
                Mesaj.Hata("Seviye durumu güncellenemedi.\n\nAyrıntı: " + ex.Message);
            }

            // Bu oyunla yeni bir seviye açıldıysa onu seçili getir.
            if (acikSeviye > oncekiAcikSeviye && cmbSeviye.SelectedIndex < cmbSeviye.Items.Count - 1)
                cmbSeviye.SelectedIndex++;
        }

        private void mnuSkorTablosu_Click(object sender, EventArgs e)
        {
            using (var skorTablosuFormu = new SkorTablosuFormu(kullanici))
                skorTablosuFormu.ShowDialog();
        }

        private void mnuGrafikRapor_Click(object sender, EventArgs e)
        {
            using (var grafikRaporFormu = new GrafikRaporFormu(kullanici))
                grafikRaporFormu.ShowDialog();
        }

        private void mnuOturumuKapat_Click(object sender, EventArgs e)
        {
            OturumKapatildi = true;
            Close();
        }

        private void mnuProgramiKapat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
