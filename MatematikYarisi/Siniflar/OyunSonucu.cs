namespace MatematikYarisi
{
    public class OyunSonucu
    {
        public int KullaniciId { get; set; }
        public string KullaniciAdi { get; set; }
        public int SeviyeId { get; set; }
        public string SeviyeAdi { get; set; }
        public int Puan { get; set; }
        public int DogruSayisi { get; set; }
        public int YanlisSayisi { get; set; }
        public bool SeviyeGecildi { get; set; }
        public DateTime Tarih { get; set; }
    }
}
