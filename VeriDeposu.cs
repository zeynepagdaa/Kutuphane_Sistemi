using System;
//Kayıt ol ekranı için bir veri deposu
//Hepsinin ortak kullandığı bir liste oluştur
namespace KutuphaneSistemi
{
    public static class VeriDeposu
    {
        
        public static KutuphaneYonetim Yonetim = new KutuphaneYonetim();
    }
}