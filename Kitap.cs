namespace KutuphaneSistemi
{
    
    public enum KitapDurumu { Musait, OduncAlindi }

    public class Kitap
    {
        public string Ad { get; set; }
        public string Yazar { get; set; }
        public string ISBN { get; set; }
        public string Kategori { get; set; }

        public KitapDurumu Durum { get; set; } = KitapDurumu.Musait;

        public Ogrenci OduncAlanOgrenci;


        public int OduncAlmaSayisi { get; set; } = 0; // İstatistik için

        public RezervasyonQueue RezervasyonSirasi { get; private set; } // Her kitap için kuyruk 

        public Kitap(string ad, string yazar, string isbn, string kategori)
        {
            Ad = ad; Yazar = yazar; ISBN = isbn; Kategori = kategori;
            RezervasyonSirasi = new RezervasyonQueue(); // Kitapla birlikte kuyruk oluşur 
        }
    }
}