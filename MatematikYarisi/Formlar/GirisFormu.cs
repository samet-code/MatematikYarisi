using Microsoft.Data.Sqlite;

namespace MatematikYarisi
{
    public partial class GirisFormu : Form
    {
        public GirisFormu()
        {
            InitializeComponent();
            ActiveControl = txtGirisKullaniciAdi;
        }

        // Enter tuşu hangi sekme açıksa onun düğmesini çalıştırsın.
        private void tabGirisKayit_SelectedIndexChanged(object sender, EventArgs e)
        {
            AcceptButton = tabGirisKayit.SelectedTab == tabGiris ? btnGirisYap : btnKayitOl;
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtGirisKullaniciAdi.Text.Trim();
            string parola = txtGirisParola.Text;

            if (kullaniciAdi == "" || parola == "")
            {
                Mesaj.Uyari("Kullanıcı adı ve parola boş bırakılamaz.");
                return;
            }

            Kullanici kullanici;
            try
            {
                kullanici = Veritabani.GirisYap(kullaniciAdi, parola);
            }
            catch (SqliteException ex)
            {
                Mesaj.Hata("Giriş sırasında veritabanı hatası oluştu.\n\nAyrıntı: " + ex.Message);
                return;
            }

            if (kullanici == null)
            {
                Mesaj.Uyari("Kullanıcı adı veya parola yanlış.");
                txtGirisParola.Clear();
                txtGirisParola.Focus();
                return;
            }

            AnaMenuyuAc(kullanici);
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKayitKullaniciAdi.Text.Trim();
            string parola = txtKayitParola.Text;

            if (kullaniciAdi == "" || parola == "")
            {
                Mesaj.Uyari("Kullanıcı adı ve parola boş bırakılamaz.");
                return;
            }
            if (!KullaniciAdiUygunMu(kullaniciAdi))
            {
                Mesaj.Uyari("Kullanıcı adı 3-20 karakter olmalı; yalnızca harf, rakam ve alt çizgi içerebilir.");
                return;
            }
            if (parola.Length < 6)
            {
                Mesaj.Uyari("Parola en az 6 karakter olmalı.");
                return;
            }
            if (parola != txtKayitParolaTekrar.Text)
            {
                Mesaj.Uyari("Girilen parolalar aynı değil.");
                return;
            }

            try
            {
                if (!Veritabani.KullaniciEkle(kullaniciAdi, parola))
                {
                    Mesaj.Uyari("Bu kullanıcı adı alınmış. Başka bir ad dene.");
                    return;
                }
            }
            catch (SqliteException ex)
            {
                Mesaj.Hata("Kayıt sırasında veritabanı hatası oluştu.\n\nAyrıntı: " + ex.Message);
                return;
            }

            Mesaj.Bilgi("Kayıt tamamlandı. Şimdi giriş yapabilirsin.");
            txtKayitKullaniciAdi.Clear();
            txtKayitParola.Clear();
            txtKayitParolaTekrar.Clear();

            tabGirisKayit.SelectedTab = tabGiris;
            txtGirisKullaniciAdi.Text = kullaniciAdi;
            txtGirisParola.Clear();
            txtGirisParola.Focus();
        }

        // Kullanıcı adı özet dosyasının adında da kullanıldığı için özel karakterlere izin verilmez.
        private bool KullaniciAdiUygunMu(string kullaniciAdi)
        {
            return kullaniciAdi.Length >= 3
                && kullaniciAdi.Length <= 20
                && kullaniciAdi.All(karakter => char.IsLetterOrDigit(karakter) || karakter == '_');
        }

        private void AnaMenuyuAc(Kullanici kullanici)
        {
            txtGirisParola.Clear();
            Hide();

            using (var anaMenuFormu = new AnaMenuFormu(kullanici))
            {
                anaMenuFormu.ShowDialog();

                if (anaMenuFormu.OturumKapatildi)
                {
                    Show();
                    Activate();
                    txtGirisParola.Focus();
                }
                else
                {
                    // Gizli giriş formu açık kalırsa program arka planda çalışmaya devam eder.
                    Close();
                }
            }
        }
    }
}
