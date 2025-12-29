namespace KutuphaneSistemi
{
    public class Ogrenci
    {
        public string Ad { get; set; }
        public string Numara { get; set; }
        public int AlinanKitapSayisi { get; set; } = 0;

        public Ogrenci(string ad, string numara)
        {
            Ad = ad; 
            Numara = numara;
        }

        public override string ToString()
        {
            return $"{Numara} - {Ad}";
        }
    }
}