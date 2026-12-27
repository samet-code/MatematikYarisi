namespace MatematikYarisi
{
    // Formlarda aynı MessageBox satırlarını tekrar yazmamak için.
    public static class Mesaj
    {
        private const string Baslik = "Matematik Yarışı";

        public static void Bilgi(string metin)
        {
            MessageBox.Show(metin, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Uyari(string metin)
        {
            MessageBox.Show(metin, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Hata(string metin)
        {
            MessageBox.Show(metin, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
