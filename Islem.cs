using System;

namespace KutuphaneSistemi
{
    public class Islem
    {
        public DateTime Tarih { get; set; } 
        public string IslemBilgisi { get; set; }
        public Kitap KitapBilgisi { get; set; }
        public Ogrenci OgrenciBilgisi { get; set; }

        public Islem(string islemBilgisi, Kitap kitap, Ogrenci ogrenci)
        {
            Tarih = DateTime.Now; // Anlık sistem saati 
            IslemBilgisi = islemBilgisi;
            KitapBilgisi = kitap;
            OgrenciBilgisi = ogrenci;
        }
    }
}