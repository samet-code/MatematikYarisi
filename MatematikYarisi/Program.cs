using Microsoft.Data.Sqlite;

namespace MatematikYarisi
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                Veritabani.TablolariOlustur();
            }
            catch (SqliteException ex)
            {
                Mesaj.Hata("Veritabanı açılamadı, program kapatılacak.\n\n" +
                           "Dosya: " + Veritabani.DosyaYolu + "\n" +
                           "Ayrıntı: " + ex.Message);
                return;
            }

            Application.Run(new GirisFormu());
        }
    }
}
