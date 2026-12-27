namespace MatematikYarisi
{
    // Soru havuzunu Veriler\sorular.txt dosyasından okur.
    // Satır biçimi: seviye;sayı1;işlem;sayı2   (örnek: 1;25;+;17)
    public static class SoruDosyasi
    {
        private const int EnBuyukSayi = 10000;

        public static readonly string DosyaYolu = Path.Combine(AppContext.BaseDirectory, "Veriler", "sorular.txt");

        // Hatalı satırlar soru listesine alınmaz, açıklamaları hataliSatirlar listesine eklenir.
        public static List<Soru> SorulariOku(int seviyeId, List<string> hataliSatirlar)
        {
            var sorular = new List<Soru>();
            string[] satirlar = File.ReadAllLines(DosyaYolu);

            for (int i = 0; i < satirlar.Length; i++)
            {
                string satir = satirlar[i].Trim();
                if (satir == "" || satir.StartsWith('#'))
                    continue;

                Soru soru = SatiriCoz(satir, out string hata);
                if (soru == null)
                    hataliSatirlar.Add($"{i + 1}. satır: {hata}");
                else if (soru.SeviyeId == seviyeId)
                    sorular.Add(soru);
            }
            return sorular;
        }

        // Satır geçerliyse Soru döndürür. Geçersizse null döndürür ve nedenini hata değişkenine yazar.
        private static Soru SatiriCoz(string satir, out string hata)
        {
            string[] parcalar = satir.Split(';');
            if (parcalar.Length != 4
                || !int.TryParse(parcalar[0], out int seviyeId)
                || !int.TryParse(parcalar[1], out int sayi1)
                || !int.TryParse(parcalar[3], out int sayi2))
            {
                hata = "biçim yanlış (seviye;sayı1;işlem;sayı2 olmalı)";
                return null;
            }

            string islem = parcalar[2].Trim();
            bool islemUygun = (seviyeId == 1 && (islem == "+" || islem == "-"))
                           || (seviyeId == 2 && (islem == "*" || islem == "/"));

            if (!islemUygun)
                hata = "seviye ile işlem uyuşmuyor (1: + ve -, 2: * ve /)";
            else if (sayi1 < -EnBuyukSayi || sayi1 > EnBuyukSayi || sayi2 < -EnBuyukSayi || sayi2 > EnBuyukSayi)
                hata = "sayılar en fazla " + EnBuyukSayi + " olabilir";
            else if (islem == "/" && sayi2 == 0)
                hata = "sıfıra bölme yapılamaz";
            else if (islem == "/" && sayi1 % sayi2 != 0)
                hata = "bölmenin sonucu tam sayı değil";
            else
                hata = null;

            if (hata != null)
                return null;

            return new Soru { SeviyeId = seviyeId, Sayi1 = sayi1, Islem = islem, Sayi2 = sayi2 };
        }
    }
}
