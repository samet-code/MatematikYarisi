using Microsoft.Data.Sqlite;

namespace MatematikYarisi
{
    // Bütün SQL sorguları bu sınıfta. Veritabanı hatası olursa SqliteException
    // çağıran forma gider, kullanıcıya mesajı form gösterir.
    public static class Veritabani
    {
        public static readonly string DosyaYolu = Path.Combine(AppContext.BaseDirectory, "matematik_yarisi.db");

        private static SqliteConnection BaglantiAc()
        {
            var ayarlar = new SqliteConnectionStringBuilder
            {
                DataSource = DosyaYolu,
                DefaultTimeout = 5 // dosya başka bir programda kilitliyse en fazla 5 saniye beklenir
            };

            var baglanti = new SqliteConnection(ayarlar.ToString());
            baglanti.Open();
            return baglanti;
        }

        // Program her açıldığında çalışır. Tablolar zaten varsa dokunmaz.
        public static void TablolariOlustur()
        {
            using var baglanti = BaglantiAc();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = @"
                CREATE TABLE IF NOT EXISTS Kullanicilar (
                    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                    KullaniciAdi TEXT COLLATE NOCASE NOT NULL UNIQUE,
                    ParolaHash   TEXT NOT NULL,
                    ParolaTuz    TEXT NOT NULL,
                    KayitTarihi  TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Seviyeler (
                    Id         INTEGER PRIMARY KEY,
                    Ad         TEXT NOT NULL,
                    SureSaniye INTEGER NOT NULL,
                    SoruPuani  INTEGER NOT NULL,
                    GecmePuani INTEGER NOT NULL
                );

                CREATE TABLE IF NOT EXISTS OyunSonuclari (
                    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                    KullaniciId  INTEGER NOT NULL REFERENCES Kullanicilar(Id),
                    SeviyeId     INTEGER NOT NULL REFERENCES Seviyeler(Id),
                    Puan         INTEGER NOT NULL,
                    DogruSayisi  INTEGER NOT NULL,
                    YanlisSayisi INTEGER NOT NULL,
                    Tarih        TEXT NOT NULL
                );

                INSERT OR IGNORE INTO Seviyeler (Id, Ad, SureSaniye, SoruPuani, GecmePuani) VALUES
                    (1, 'Seviye 1 - Toplama ve Çıkarma', 60, 10, 60),
                    (2, 'Seviye 2 - Çarpma ve Bölme',    45, 20, 120);";
            komut.ExecuteNonQuery();
        }

        // Kullanıcı adı daha önce alınmışsa kayıt eklenmez ve false döner.
        public static bool KullaniciEkle(string kullaniciAdi, string parola)
        {
            string tuz = ParolaIslemleri.TuzUret();

            using var baglanti = BaglantiAc();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = @"
                INSERT OR IGNORE INTO Kullanicilar (KullaniciAdi, ParolaHash, ParolaTuz, KayitTarihi)
                VALUES (@kullaniciAdi, @parolaHash, @parolaTuz, @kayitTarihi)";
            komut.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
            komut.Parameters.AddWithValue("@parolaHash", ParolaIslemleri.HashHesapla(parola, tuz));
            komut.Parameters.AddWithValue("@parolaTuz", tuz);
            komut.Parameters.AddWithValue("@kayitTarihi", DateTime.Now);
            return komut.ExecuteNonQuery() == 1;
        }

        // Kullanıcı adı ya da parola yanlışsa null döner.
        public static Kullanici GirisYap(string kullaniciAdi, string parola)
        {
            using var baglanti = BaglantiAc();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = @"
                SELECT Id, KullaniciAdi, ParolaHash, ParolaTuz
                FROM Kullanicilar
                WHERE KullaniciAdi = @kullaniciAdi";
            komut.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);

            using var okuyucu = komut.ExecuteReader();
            if (!okuyucu.Read())
                return null;

            if (!ParolaIslemleri.ParolaDogruMu(parola, okuyucu.GetString(3), okuyucu.GetString(2)))
                return null;

            return new Kullanici
            {
                Id = okuyucu.GetInt32(0),
                KullaniciAdi = okuyucu.GetString(1)
            };
        }

        public static List<Seviye> SeviyeleriGetir()
        {
            var seviyeler = new List<Seviye>();

            using var baglanti = BaglantiAc();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = "SELECT Id, Ad, SureSaniye, SoruPuani, GecmePuani FROM Seviyeler ORDER BY Id";

            using var okuyucu = komut.ExecuteReader();
            while (okuyucu.Read())
            {
                seviyeler.Add(new Seviye
                {
                    Id = okuyucu.GetInt32(0),
                    Ad = okuyucu.GetString(1),
                    SureSaniye = okuyucu.GetInt32(2),
                    SoruPuani = okuyucu.GetInt32(3),
                    GecmePuani = okuyucu.GetInt32(4)
                });
            }
            return seviyeler;
        }

        // Kullanıcının oynayabileceği en yüksek seviyenin numarası:
        // geçtiği en yüksek seviyenin bir fazlası, hiç geçmediyse 1.
        public static int AcikSeviyeGetir(int kullaniciId)
        {
            using var baglanti = BaglantiAc();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = @"
                SELECT COALESCE(MAX(s.Id), 0) + 1
                FROM OyunSonuclari o
                JOIN Seviyeler s ON s.Id = o.SeviyeId
                WHERE o.KullaniciId = @kullaniciId AND o.Puan >= s.GecmePuani";
            komut.Parameters.AddWithValue("@kullaniciId", kullaniciId);
            return Convert.ToInt32(komut.ExecuteScalar());
        }

        public static void SonucEkle(OyunSonucu sonuc)
        {
            using var baglanti = BaglantiAc();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = @"
                INSERT INTO OyunSonuclari (KullaniciId, SeviyeId, Puan, DogruSayisi, YanlisSayisi, Tarih)
                VALUES (@kullaniciId, @seviyeId, @puan, @dogruSayisi, @yanlisSayisi, @tarih)";
            komut.Parameters.AddWithValue("@kullaniciId", sonuc.KullaniciId);
            komut.Parameters.AddWithValue("@seviyeId", sonuc.SeviyeId);
            komut.Parameters.AddWithValue("@puan", sonuc.Puan);
            komut.Parameters.AddWithValue("@dogruSayisi", sonuc.DogruSayisi);
            komut.Parameters.AddWithValue("@yanlisSayisi", sonuc.YanlisSayisi);
            komut.Parameters.AddWithValue("@tarih", sonuc.Tarih);
            komut.ExecuteNonQuery();
        }

        // seviyeId ya da kullaniciId için 0 verilirse o filtre uygulanmaz.
        public static List<OyunSonucu> SkorlariGetir(int seviyeId, int kullaniciId)
        {
            var skorlar = new List<OyunSonucu>();

            using var baglanti = BaglantiAc();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = @"
                SELECT k.KullaniciAdi, s.Ad, o.Puan, o.DogruSayisi, o.YanlisSayisi, o.Tarih
                FROM OyunSonuclari o
                JOIN Kullanicilar k ON k.Id = o.KullaniciId
                JOIN Seviyeler s ON s.Id = o.SeviyeId
                WHERE (@seviyeId = 0 OR o.SeviyeId = @seviyeId)
                  AND (@kullaniciId = 0 OR o.KullaniciId = @kullaniciId)
                ORDER BY o.Puan DESC, o.Tarih";
            komut.Parameters.AddWithValue("@seviyeId", seviyeId);
            komut.Parameters.AddWithValue("@kullaniciId", kullaniciId);

            using var okuyucu = komut.ExecuteReader();
            while (okuyucu.Read())
            {
                skorlar.Add(new OyunSonucu
                {
                    KullaniciAdi = okuyucu.GetString(0),
                    SeviyeAdi = okuyucu.GetString(1),
                    Puan = okuyucu.GetInt32(2),
                    DogruSayisi = okuyucu.GetInt32(3),
                    YanlisSayisi = okuyucu.GetInt32(4),
                    Tarih = okuyucu.GetDateTime(5)
                });
            }
            return skorlar;
        }

        // LEFT JOIN sayesinde hiç oynanmamış seviye de 0 değerleriyle listede kalır.
        // kullaniciId için 0 verilirse bütün oyuncular hesaba katılır.
        public static List<SeviyeRaporu> SeviyeRaporuGetir(int kullaniciId)
        {
            var raporlar = new List<SeviyeRaporu>();

            using var baglanti = BaglantiAc();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = @"
                SELECT s.Ad,
                       COUNT(o.Id),
                       COALESCE(MAX(o.Puan), 0),
                       COALESCE(AVG(o.Puan), 0),
                       COALESCE(SUM(o.DogruSayisi), 0),
                       COALESCE(SUM(o.YanlisSayisi), 0)
                FROM Seviyeler s
                LEFT JOIN OyunSonuclari o
                       ON o.SeviyeId = s.Id AND (@kullaniciId = 0 OR o.KullaniciId = @kullaniciId)
                GROUP BY s.Id, s.Ad
                ORDER BY s.Id";
            komut.Parameters.AddWithValue("@kullaniciId", kullaniciId);

            using var okuyucu = komut.ExecuteReader();
            while (okuyucu.Read())
            {
                raporlar.Add(new SeviyeRaporu
                {
                    SeviyeAdi = okuyucu.GetString(0),
                    OyunSayisi = okuyucu.GetInt32(1),
                    EnYuksekPuan = okuyucu.GetInt32(2),
                    OrtalamaPuan = okuyucu.GetDouble(3),
                    DogruSayisi = okuyucu.GetInt32(4),
                    YanlisSayisi = okuyucu.GetInt32(5)
                });
            }
            return raporlar;
        }
    }
}
