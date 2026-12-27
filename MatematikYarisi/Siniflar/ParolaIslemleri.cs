using System.Security.Cryptography;

namespace MatematikYarisi
{
    // Parola veritabanına yazılmaz. Her kullanıcı için rastgele bir tuz üretilir
    // ve parolanın yalnızca PBKDF2 ile hesaplanan hash değeri saklanır.
    public static class ParolaIslemleri
    {
        private const int TuzUzunlugu = 16;
        private const int HashUzunlugu = 32;
        private const int TekrarSayisi = 600000;

        public static string TuzUret()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(TuzUzunlugu));
        }

        public static string HashHesapla(string parola, string tuz)
        {
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                parola, Convert.FromBase64String(tuz), TekrarSayisi, HashAlgorithmName.SHA256, HashUzunlugu);
            return Convert.ToBase64String(hash);
        }

        public static bool ParolaDogruMu(string parola, string tuz, string kayitliHash)
        {
            byte[] girilenHash = Convert.FromBase64String(HashHesapla(parola, tuz));
            return CryptographicOperations.FixedTimeEquals(girilenHash, Convert.FromBase64String(kayitliHash));
        }
    }
}
