using System;
using System.Collections.Generic;

namespace KutuphaneSistemi
{
    
    public class KitapNode { public Kitap Data; public KitapNode Next; public KitapNode(Kitap d) { Data = d; } }
    public class OgrenciNode { public Ogrenci Data; public OgrenciNode Next; public OgrenciNode(Ogrenci d) { Data = d; } }
    public class IslemNode { public Islem Data; public IslemNode Next; public IslemNode(Islem d) { Data = d; } }

    public class KutuphaneYonetim
    {
        private KitapNode kitapHead;
        private OgrenciNode ogrenciHead;
        private IslemNode islemHead;
        public LogStack LogKayitları { get; set; }

        public KutuphaneYonetim()
        {
            LogKayitları = new LogStack();
            OrnekVeriYukle(); 
        }

        
        public void KitapEkle(Kitap kitap) 
        {
            KitapNode newNode = new KitapNode(kitap);
            if (kitapHead == null) kitapHead = newNode;
            else { KitapNode temp = kitapHead; while (temp.Next != null) temp = temp.Next; temp.Next = newNode; }
        }

        
        public void OgrenciEkle(Ogrenci ogrenci) 
        {
            OgrenciNode newNode = new OgrenciNode(ogrenci);
            if (ogrenciHead == null) ogrenciHead = newNode;
            else { OgrenciNode temp = ogrenciHead; while (temp.Next != null) temp = temp.Next; temp.Next = newNode; }
        }

        
        public Kitap KitapAra(string metin) // Arama algoritması 
        {
            KitapNode current = kitapHead;
            while (current != null)
            {
                if (current.Data.Ad.ToLower().Contains(metin.ToLower())) return current.Data;
                current = current.Next;
            }
            return null;
        }

        public string KitapOduncVer(Ogrenci ogrenci, Kitap kitap)
        {
            if (kitap.Durum == KitapDurumu.Musait) //Kitap müsaitse alınabilir
            {
                kitap.Durum = KitapDurumu.OduncAlindi;
                kitap.OduncAlmaSayisi++;
                LogKayitları.Push($"{DateTime.Now}: {kitap.Ad} ödünç alındı ({ogrenci.Ad})."); 
                return "İşlem Başarılı: Kitap ödünç verildi.";
            }
            else //Kiatp hali hazırda ödünç alınmışsa rezervasyon kuyruğunda bekle
            {
                kitap.RezervasyonSirasi.Enqueue(ogrenci); 
                LogKayitları.Push($"{DateTime.Now}: {kitap.Ad} meşgul, rezervasyona eklendi ({ogrenci.Ad})."); //Kuyrukta kaçıncı sırada olduğunuz yazdırılır.
                return $"Kitap Meşgul. Kuyruk Pozisyonu: {kitap.RezervasyonSirasi.Count}"; 
            }
        }

        public string KitapIadeAl(Kitap kitap)
        {
            LogKayitları.Push($"{DateTime.Now}: {kitap.Ad} iade edildi."); // İşlem başarılı

             if (!kitap.RezervasyonSirasi.IsEmpty()) //Rezervasyon kuyruğunda bekleyen var mı?
            {
                Ogrenci siradaki = kitap.RezervasyonSirasi.Dequeue(); 
                kitap.OduncAlmaSayisi++;
                LogKayitları.Push($"{DateTime.Now}: {kitap.Ad} otomatik olarak {siradaki.Ad} kişisine atandı."); //Sırada beklyen varsa kitap otomatik ona atanır.
                return $"Kitap İade Edildi ve Sıradaki Öğrenciye ({siradaki.Ad}) Atandı.";
            }

            kitap.Durum = KitapDurumu.Musait; //Rezervasyon sırasında bekleyen yoksa kitap müsait
            return "Kitap İade Edildi.";
        }

        
        public List<Kitap> GetEnSevilenKitaplar() // En çok ödünç alınan kitapları listele
        {
            List<Kitap> liste = new List<Kitap>();
            KitapNode current = kitapHead;
            while (current != null) { liste.Add(current.Data); current = current.Next; }

            //Buble sort algoritması 
            for (int i = 0; i < liste.Count - 1; i++)
                for (int j = 0; j < liste.Count - i - 1; j++)
                    if (liste[j].OduncAlmaSayisi < liste[j + 1].OduncAlmaSayisi)
                    {
                        var temp = liste[j]; liste[j] = liste[j + 1]; liste[j + 1] = temp;
                    }
            return liste;
        }

        
        private void OrnekVeriYukle() 
        {
            //Örnek olarak manuel 10 kitap, 5 öğrenci  ekledim.
            KitapEkle(new Kitap("Beyaz Zambaklar Ülkesinde", "Petrov", "978001", "Deneme"));
            KitapEkle(new Kitap("Sefiller", "Victor Hugo", "978002", "Roman"));
            KitapEkle(new Kitap("Dorian Gray'in Portresi", "Oscar Wilde", "978003", "Roman"));
            KitapEkle(new Kitap("Nutuk", "M. K. Atatürk", "978004", "Tarih"));
            KitapEkle(new Kitap("Simyacı", "Paulo Coelho", "978005", "Roman"));
            KitapEkle(new Kitap("Garip", "Orhan Veli", "978006", "Şiir"));
            KitapEkle(new Kitap("Mor Salkımlı Ev", "H. E. Adıvar", "978007", "Biyografi"));
            KitapEkle(new Kitap("Dune", "Frank Herbert", "978008", "Bilim Kurgu"));
            KitapEkle(new Kitap("Açık Yapıt", "Umberto Eco", "978009", "İnceleme"));
            KitapEkle(new Kitap("Büyük Saat", "Turgut Uyar", "978010", "Şiir"));

            OgrenciEkle(new Ogrenci("Zeynep Ağda", "240601002"));
            OgrenciEkle(new Ogrenci("Ece Demir", "220101002"));
            OgrenciEkle(new Ogrenci("Büşra Timur", "230101043"));
            OgrenciEkle(new Ogrenci("Işıl Yıldız", "240113004"));
            OgrenciEkle(new Ogrenci("Derya Akbulut", "210101005"));

            LogKayitları.Push($"{DateTime.Now}: Sistem başlatıldı ve örnek veriler yüklendi.");
        }
    }
}