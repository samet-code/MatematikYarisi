using Microsoft.Data.Sqlite;

namespace MatematikYarisi
{
    public partial class OyunFormu : Form
    {
        // Bir oyunda sorulan soru sayısı.
        public const int SoruSayisi = 10;

        private readonly Kullanici kullanici;
        private readonly Seviye seviye;
        private readonly List<Soru> sorular;
        private readonly List<string> cevaplar = new List<string>();

        private int soruSirasi;
        private int kalanSure;
        private int puan;
        private int dogruSayisi;
        private int yanlisSayisi;

        // Oyun bitince doldurulur, ana menü sonucu buradan okur.
        // Oyun yarıda bırakılırsa null kalır.
        public OyunSonucu Sonuc { get; private set; }

        public OyunFormu(Kullanici kullanici, Seviye seviye, List<Soru> soruHavuzu)
        {
            InitializeComponent();
            this.kullanici = kullanici;
            this.seviye = seviye;
            sorular = soruHavuzu.OrderBy(soru => Random.Shared.Next()).Take(SoruSayisi).ToList();
            kalanSure = seviye.SureSaniye;
        }

        private void OyunFormu_Load(object sender, EventArgs e)
        {
            lblOyuncu.Text = "Oyuncu: " + kullanici.KullaniciAdi;
            lblSeviye.Text = seviye.Ad;
            SureVePuaniGoster();
            SoruyuGoster();
            tmrSure.Start();
        }

        private void SureVePuaniGoster()
        {
            lblKalanSure.Text = "Süre: " + kalanSure + " sn";
            lblKalanSure.ForeColor = kalanSure <= 10 ? Color.Gold : Color.White;
            lblPuan.Text = "Puan: " + puan;
        }

        private void SoruyuGoster()
        {
            lblSoruNo.Text = $"Soru {soruSirasi + 1} / {sorular.Count}";
            lblSoru.Text = sorular[soruSirasi].Metin + " = ?";
            txtCevap.Clear();
            txtCevap.Focus();
        }

        private void GeriBildirimGoster(string metin, Color renk)
        {
            lblGeriBildirim.Text = metin;
            lblGeriBildirim.ForeColor = renk;
        }

        private void tmrSure_Tick(object sender, EventArgs e)
        {
            kalanSure--;
            SureVePuaniGoster();
            if (kalanSure <= 0)
                OyunuBitir("Süre doldu!");
        }

        // Boş ya da sayı olmayan cevap yanlış sayılmaz. Uyarı için MessageBox değil etiket
        // kullanılır, çünkü mesaj kutusu açıkken süre akmaya devam eder.
        private void btnCevapla_Click(object sender, EventArgs e)
        {
            string girilen = txtCevap.Text.Trim();
            if (girilen == "")
            {
                GeriBildirimGoster("Cevap alanı boş. Bir sayı yazmalısın.", Color.Chocolate);
                txtCevap.Focus();
                return;
            }
            if (!int.TryParse(girilen, out int cevap))
            {
                GeriBildirimGoster("Cevap bir tam sayı olmalı.", Color.Chocolate);
                txtCevap.Focus();
                txtCevap.SelectAll();
                return;
            }

            CevabiDegerlendir(cevap);

            soruSirasi++;
            if (soruSirasi < sorular.Count)
                SoruyuGoster();
            else
                OyunuBitir("Tüm soruları cevapladın!");
        }

        private void CevabiDegerlendir(int cevap)
        {
            Soru soru = sorular[soruSirasi];
            string dogruIslem = soru.Metin + " = " + soru.DogruCevap;

            if (cevap == soru.DogruCevap)
            {
                dogruSayisi++;
                puan += seviye.SoruPuani;
                GeriBildirimGoster($"Doğru! +{seviye.SoruPuani} puan", Color.Green);
                cevaplar.Add($"{soruSirasi + 1}) {dogruIslem} | senin cevabın: {cevap} | doğru");
            }
            else
            {
                yanlisSayisi++;
                GeriBildirimGoster("Yanlış. " + dogruIslem, Color.Firebrick);
                cevaplar.Add($"{soruSirasi + 1}) {dogruIslem} | senin cevabın: {cevap} | yanlış");
            }
            SureVePuaniGoster();
        }

        private void OyunuBitir(string baslik)
        {
            tmrSure.Stop();

            Sonuc = new OyunSonucu
            {
                KullaniciId = kullanici.Id,
                KullaniciAdi = kullanici.KullaniciAdi,
                SeviyeId = seviye.Id,
                SeviyeAdi = seviye.Ad,
                Puan = puan,
                DogruSayisi = dogruSayisi,
                YanlisSayisi = yanlisSayisi,
                SeviyeGecildi = puan >= seviye.GecmePuani,
                Tarih = DateTime.Now
            };

            int cevaplanmayan = sorular.Count - dogruSayisi - yanlisSayisi;
            SonucuGoster(baslik, cevaplanmayan);
            SonucuKaydet(cevaplanmayan);
        }

        private void SonucuGoster(string baslik, int cevaplanmayan)
        {
            lblSonucBaslik.Text = baslik;
            lblSonucPuan.Text = puan + " puan";
            lblSonucDetay.Text = $"Doğru: {dogruSayisi}     Yanlış: {yanlisSayisi}     Cevaplanmayan: {cevaplanmayan}\n";
            lblSonucDetay.Text += Sonuc.SeviyeGecildi
                ? "Tebrikler, bu seviyeyi geçtin!"
                : $"Seviyeyi geçmek için {seviye.GecmePuani} puan gerekiyor.";

            pnlOyun.Visible = false;
            pnlSonuc.Visible = true;

            // Süre dolduğu anda basılan Enter, sonuç ekranını okumadan kapatmasın.
            ActiveControl = null;
        }

        // Veritabanı ve dosya ayrı ayrı denenir, biri hata verirse diğeri yine kaydedilir.
        private void SonucuKaydet(int cevaplanmayan)
        {
            try
            {
                Veritabani.SonucEkle(Sonuc);
            }
            catch (SqliteException ex)
            {
                Mesaj.Hata("Oyun sonucu veritabanına kaydedilemedi.\n\nAyrıntı: " + ex.Message);
            }

            try
            {
                string dosyaYolu = OzetDosyasi.Kaydet(Sonuc, cevaplar, cevaplanmayan);
                lblOzetDosyasi.Text = "Oyun özeti şu dosyaya kaydedildi:\n" + dosyaYolu;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                lblOzetDosyasi.Text = "Oyun özeti dosyaya yazılamadı: " + ex.Message;
            }
        }

        private void btnAnaMenuyeDon_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void OyunFormu_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Sonuc != null)
                return;

            tmrSure.Stop();
            DialogResult secim = MessageBox.Show(
                "Oyun bitmedi. Şimdi çıkarsan bu oyunun puanı kaydedilmez.\n\nÇıkmak istiyor musun?",
                "Matematik Yarışı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (secim == DialogResult.No)
            {
                e.Cancel = true;
                tmrSure.Start();
            }
        }
    }
}
