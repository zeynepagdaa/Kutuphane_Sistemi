#nullable disable
using System;  
using System.Collections.Generic;

namespace KutuphaneSistemi
{
    public class KutuphaneYonetim
    {
        //Kitap Düğümü
        public class KitapNode
        {
            public Kitap Data;
            public KitapNode Next;
            public KitapNode(Kitap d)
            {
                Data = d;
                Next = null;
            }
        }

        // Öğrenci Düğümü
        public class OgrenciNode
        {
            public Ogrenci Data;
            public OgrenciNode Next;
            public OgrenciNode(Ogrenci d)
            {
                Data = d;
                Next = null;
            }
        }

        // İşlem Düğümü
        public class IslemNode
        {
            public Islem Data;
            public IslemNode Next;
            public IslemNode(Islem d)
            {
                Data = d;
                Next = null;
            }
        }
        private KitapNode kitapHead;
        private OgrenciNode ogrenciHead;
        private IslemNode islemHead;

        public LogStack LogKayitlari { get; set; }

        public KutuphaneYonetim()
        {
            LogKayitlari = new LogStack();
            OrnekVeriYukle();
        }
        public void KitapEkle(Kitap kitap)
        {
            KitapNode newNode = new KitapNode(kitap);
            if (kitapHead == null) kitapHead = newNode;
            else
            {
                KitapNode temp = kitapHead;
                while (temp.Next != null) temp = temp.Next;
                temp.Next = newNode;
            }
        }


        public void OgrenciEkle(Ogrenci ogrenci)
        {
            OgrenciNode newNode = new OgrenciNode(ogrenci);
            if (ogrenciHead == null) ogrenciHead = newNode;
            else
            {
                OgrenciNode temp = ogrenciHead;
                while (temp.Next != null) temp = temp.Next;
                temp.Next = newNode;
            }
        }

        public Kitap KitapAra(string metin)
        {
            // Eğer aranan metin boşsa işlem yapma
            if (string.IsNullOrEmpty(metin)) return null;

            KitapNode current = kitapHead;
            while (current != null)
            {
                // current.Data veya Ad null ise hata vermemesi için kontrol
                if (current.Data != null &&
                    current.Data.Ad != null &&
                    current.Data.Ad.ToLower().Contains(metin.ToLower()))
                {
                    return current.Data;
                }
                current = current.Next;
            }
            return null;
        }

        public string KitapOduncVer(Ogrenci ogrenci, Kitap kitap)
        {
            if (kitap.Durum == KitapDurumu.Musait)   // Kitap müsaitse ödünç verilir
            {
                kitap.Durum = KitapDurumu.OduncAlindi;
                kitap.OduncAlmaSayisi++;   //istatistik için
                ogrenci.AlinanKitapSayisi++;    //hesap bilgilerinde görünür
                kitap.OduncAlanOgrenci = ogrenci;

                LogKayitlari.Push($"{DateTime.Now}: {kitap.Ad} ödünç alındı ({ogrenci.Ad})."); //Rezervasyon işlemi başarılı
                return "İşlem Başarılı: Kitap ödünç verildi.";
            }
            else  // Kitap hali hazırda ödünç alınmışsa kullanıcı beklemeye alınır
            {
                kitap.RezervasyonSirasi.Enqueue(ogrenci);
                LogKayitlari.Push($"{DateTime.Now}: {kitap.Ad} için rezervasyon yapıldı ({ogrenci.Ad})."); // Rezervasyon işlemi başarılı
                return $"Kitap Meşgul. Kuyruk Pozisyonu: {kitap.RezervasyonSirasi.Count}"; //Bekleme sırasında kaçıncı kişi olduğu yazdırılır
            }
        }

        public string KitapIadeAl(Kitap kitap)
        {
            LogKayitlari.Push($"{DateTime.Now}: {kitap.Ad} iade edildi."); // Alınan kitap geri iade edildi.

            if (!kitap.RezervasyonSirasi.IsEmpty()) //Rezervasyon sırası doluysa:
            {
                Ogrenci siradaki = kitap.RezervasyonSirasi.Dequeue();
                kitap.OduncAlmaSayisi++;  //Otomatik olarak sıradaki kişiye geçer
                kitap.Durum = KitapDurumu.OduncAlindi;
                kitap.OduncAlanOgrenci = siradaki;
                kitap.OduncAlmaSayisi++;
                siradaki.AlinanKitapSayisi++;

                LogKayitlari.Push($"{DateTime.Now}: {kitap.Ad} iade edildi."); //İade başarılı LogKayitlari'na yazılır.
                LogKayitlari.Push($"{DateTime.Now}: {kitap.Ad} otomatik olarak {siradaki.Ad} kişisine atandı.");
                //İade edilen kitabı almak için bekleyen varsa kitap otomatik olarak ona geçer.

                return $"Kitap İade Edildi ve Sıradaki Öğrenciye ({siradaki.Ad}) Atandı.";
            }
            if (kitap.OduncAlanOgrenci == null)
                return "Hata: Kitap zaten kütüphanede.";  //Alınmamış kitap iade edilemez.

            
            kitap.OduncAlanOgrenci.AlinanKitapSayisi--;  //Öğrencinin sahip olduğu kitap sayısı -1
            kitap.OduncAlanOgrenci = null;
            kitap.Durum = KitapDurumu.Musait;  //Rezervasyon sırasında bekleyen yoksa kitap müsait
            return "Kitap İade Edildi.";
        }
        
        public Kitap[] GetTumKitaplar()
        {
            // Kaç kitap var 
            int count = 0;
            KitapNode temp = kitapHead;
            while (temp != null) { count++; temp = temp.Next; }

            //Kitap dizsi 
            Kitap[] kitaplar = new Kitap[count];
            temp = kitapHead;
            int i = 0;
            while (temp != null)
            {
                kitaplar[i] = temp.Data;
                temp = temp.Next;
                i++;
            }
            return kitaplar;
        }

        
        public Kitap[] GetEnSevilenKitaplar()
        {
            Kitap[] kitaplar = GetTumKitaplar(); // Yukarıdaki metodu kullanır

            // Bubble Sort Algoritması 
            for (int i = 0; i < kitaplar.Length - 1; i++)
            {
                for (int j = 0; j < kitaplar.Length - i - 1; j++)
                {
                    // Büyükten küçüğe sıralama
                    if (kitaplar[j].OduncAlmaSayisi < kitaplar[j + 1].OduncAlmaSayisi)
                    {
                        Kitap temp = kitaplar[j];
                        kitaplar[j] = kitaplar[j + 1];
                        kitaplar[j + 1] = temp;
                    }
                }
            }

            // İlk 5 tanesini döndür
            int topCount = Math.Min(5, kitaplar.Length);
            Kitap[] top5 = new Kitap[topCount];
            for (int k = 0; k < topCount; k++) top5[k] = kitaplar[k];

            return top5;
        }

        public bool KitapVarMi(string isbn)
        {
            KitapNode current = kitapHead;
            while (current != null)
            {
                // ISBN eşleşiyor mu kontrol et
                if (current.Data.ISBN == isbn)
                {
                    return true; // Evet, bu kitap zaten var
                }
                current = current.Next;
            }
            return false; // Hayır, bu ISBN ile kayıtlı kitap yok
        }

        public bool OgrenciVarMi(string numara)
        {
            OgrenciNode current = ogrenciHead;
            while (current != null)
            {
                // Numara eşleşiyor mu kontrol et
                if (current.Data.Numara == numara)
                {
                    return true; // Evet, bu öğrenci zaten var
                }
                current = current.Next;
            }
            return false; // Hayır, bu numara ile kayıtlı öğrenci yok
        }


        public Ogrenci OgrenciBul(string ogrenciNo)
        {
            OgrenciNode current = ogrenciHead; // Listemizin başı
            while (current != null)
            {
                // Öğrenci numarası eşleşiyor mu? 
                if (current.Data.Numara == ogrenciNo)
                {
                    return current.Data; // Öğrenciyi bulduk, döndür
                }
                current = current.Next; // Bir sonraki düğüme geç
            }
            return null; //öğrenci bulunamadı
        }

        private void OrnekVeriYukle()
        {
            //Örnek olarak 10 öğrenciyi manuel ekledim.
            KitapEkle(new Kitap("Beyaz Zambaklar Ülkesinde", "Grigori Petrov", "978001", "Deneme"));
            KitapEkle(new Kitap("Sefiller", "Victor Hugo", "978002", "Roman"));
            KitapEkle(new Kitap("Dorian Gray'in Portresi", "Oscar Wilde", "978003", "Roman"));
            KitapEkle(new Kitap("Nutuk", "Mustafa Kemal Atatürk", "978004", "Tarih"));
            KitapEkle(new Kitap("Simyacı", "Paulo Coelho", "978005", "Roman"));
            KitapEkle(new Kitap("Garip", "Orhan Veli", "978006", "Şiir"));
            KitapEkle(new Kitap("Mor Salkımlı Ev", "Halide Edip Adıvar", "978007", "Biyografi"));
            KitapEkle(new Kitap("Dune", "Frank Herbert", "978008", "Bilim Kurgu"));
            KitapEkle(new Kitap("Açık Yapıt", "Uncerto Eco", "978009", "İnceleme"));
            KitapEkle(new Kitap("Büyük Saat", "Turgut Uyar", "978010", "Şiir"));

            //Örnek olarak manuel 5 öğrenci ekledim.
            OgrenciEkle(new Ogrenci("Zeynep Ağda", "240601002"));
            OgrenciEkle(new Ogrenci("Ece Demir", "220101002"));
            OgrenciEkle(new Ogrenci("Büşra Timur", "230101043"));
            OgrenciEkle(new Ogrenci("Işıl Yıldız", "240113004"));
            OgrenciEkle(new Ogrenci("Derya Akbulut", "210101005"));


            LogKayitlari.Push($"{DateTime.Now}: Sistem başlatıldı ve örnek veriler yüklendi.");
        }

    }
}

    
   