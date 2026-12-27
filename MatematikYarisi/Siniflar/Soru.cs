namespace MatematikYarisi
{
    public class Soru
    {
        public int SeviyeId { get; set; }
        public int Sayi1 { get; set; }
        public string Islem { get; set; }
        public int Sayi2 { get; set; }

        public int DogruCevap
        {
            get
            {
                switch (Islem)
                {
                    case "+": return Sayi1 + Sayi2;
                    case "-": return Sayi1 - Sayi2;
                    case "*": return Sayi1 * Sayi2;
                    default: return Sayi1 / Sayi2;
                }
            }
        }

        // Dosyadaki * ve / işaretleri ekranda × ve ÷ olarak gösterilir.
        public string Metin
        {
            get { return Sayi1 + " " + Islem.Replace("*", "×").Replace("/", "÷") + " " + Sayi2; }
        }
    }
}
