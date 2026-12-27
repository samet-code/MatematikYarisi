using System.Text;

namespace MatematikYarisi
{
    // Her oyunun özetini OyunOzetleri klasörüne ayrı bir metin dosyası olarak yazar.
    // Dosya adı: kullaniciAdi_yyyyMMdd_HHmmss.txt
    public static class OzetDosyasi
    {
        public static readonly string KlasorYolu = Path.Combine(AppContext.BaseDirectory, "OyunOzetleri");

        // Yazılan dosyanın tam yolunu döndürür.
        public static string Kaydet(OyunSonucu sonuc, List<string> cevaplar, int cevaplanmayanSayisi)
        {
            var satirlar = new List<string>
            {
                "MATEMATİK YARIŞI - OYUN ÖZETİ",
                "-----------------------------",
                "Oyuncu         : " + sonuc.KullaniciAdi,
                "Seviye         : " + sonuc.SeviyeAdi,
                "Tarih          : " + sonuc.Tarih.ToString("dd.MM.yyyy HH:mm:ss"),
                "Puan           : " + sonuc.Puan,
                "Doğru cevap    : " + sonuc.DogruSayisi,
                "Yanlış cevap   : " + sonuc.YanlisSayisi,
                "Cevaplanmayan  : " + cevaplanmayanSayisi,
                "Seviye geçildi : " + (sonuc.SeviyeGecildi ? "Evet" : "Hayır"),
                "",
                "Verilen cevaplar:"
            };
            satirlar.AddRange(cevaplar);

            Directory.CreateDirectory(KlasorYolu);
            string dosyaYolu = Path.Combine(KlasorYolu, $"{sonuc.KullaniciAdi}_{sonuc.Tarih:yyyyMMdd_HHmmss}.txt");
            File.WriteAllLines(dosyaYolu, satirlar, Encoding.UTF8);
            return dosyaYolu;
        }
    }
}
