using KutuphaneSistemi;
using System;
using static KutuphaneSistemi.Program;

namespace KutuphaneSistemi
{
	public class Program
	{
		public class QueueNode
		{
			public Student Data { get; set; }
			public QueueNode Next { get; set; }

			public QueueNode(Student data)
			{
				Data = data;
				Next = null;
			}

		}
		public class RezervasyonQueue
		{
			private QueueNode front;
			private QueueNode rear;

			public int Count { get; private set; } = 0;

			public void Enqueue(Student student)  //Kuyruğa ekleme
			{
				QueueNode newNode = new QueueNode(student);

				if (IsEmpty())
				{
					front = newNode;
					rear = newNode;
				}
				else
				{
					rear.Next = newNode;
					rear = newNode;
				}
				Count++;
			}
			public Student Dequeue()  //Kuyruktan çıkarma
			{
				if (IsEmpty())
					return null;
				Student data = front.Data;
				front = front.Next;

				if (front == null)
					rear = null;
				Count--;
				return data;
			}
			public bool IsEmpty()  //Kuyruğun boş olup olmadığını kontrol etme
			{
				return Count == 0;
			}
		}
		public class StackNode
		{
			public string Data { get; set; }
			public StackNode Next { get; set; }

			public StackNode(string data)
			{
				Data = data;
				Next = null;
			}
		}
		public class LogStack
		{
			private StackNode top;
			public int Count { get; private set; } = 0;


			public void Push(string LogMessage)   //Yığına ekleme
			{
				StackNode newNode = new StackNode(LogMessage);
				newNode.Next = top;
				top = newNode;
				Count++;
			}
			public string Pop()  //Yığından çıkarma
			{
				if (IsEmpty())
					return null;
				string data = top.Data;
				top = top.Next;
				Count--;
				return data;
			}
			public bool IsEmpty()
			{
				return Count == 0;
			}
		}
		public enum KitapDurumu { Musait, OduncAlindi }  //Müsait=0 , Ödünç Alındı =1

		public class Kitap
		{
			public string Ad { get; set; }
			public string Yazar { get; set; }
			public string ISBN { get; set; }
			public string Kategori { get; set; }


			public KitapDurumu Durum { get; set; } = KitapDurumu.Musait;

			public RezervasyonQueue RezervasyonSirasi { get; private set; }  //Rezervasyon kuyruğunu çağırıyoruz

			public int OduncAlmaSayisi { get; set; } = 0;  //Ödünç alma sayısının istatistiğini tutuyorum.

			public Kitap(string ad, string yazar, string isbn, string kategori)
			{
				Ad = ad;
				Yazar = yazar;
				ISBN = isbn;
				Kategori = kategori;
				RezervasyonSirasi = new RezervasyonQueue();
				// Her kitap oluştuğunda rezervasyon için kuyruk da oluşur.
			}
		}

		public class Ogrenci
		{
			public string Ad { get; set; }
			public string Numara { get; set; }

			public int AlinanKitapSayisi { get; set; } = 0;
			//Bir öğrencinin kaç kitap ödünç aldığını tutar.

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
		public class Islem
		{
			public DateTime Tarih { get; set; }
			public string IslemBilgisi { get; set; }
			public Kitap KitapBilgisi { get; set; }
			public Ogrenci OgrenciBilgisi { get; set; }

			public Islem(string islemBilgisi, Kitap kitap, Ogrenci ogrenci)
			{
				Tarih = DateTime.Now; //Anlık sistem tarih ve saati kullanılır.
				IslemBilgisi = islemBilgisi;
				Kitap = kitap;
				Ogrenci = ogrenci;

				//Tarih'i parametre olarak almadık çünkü dışarıdan gelen ve unique bir bilgi değil. 
			}
		}
		//Kitap ve Öğrenci Bağlı Listeleri
		public class KitapNode
		{
			public KitapData {get; set;}
			public KitapNode Next {get; set;}
			
			public KitapNode (Kitap data)
			{
			Data = data;
			Next = null;
			}		
		}
		public class OgrenciNode
		{
			public OgrenciData {get; set;}
			public OgrenciNode Next { get; set; }

			public OgrenciNode (Ogrenci data)
			{
				Data = data;
				Next = null;
			}
		}


	}
	public class KutuphaneYonetim
	{
		private KitapNode kitapHead;
		private OgrenciNode ogrenciHead;
		private IslemNode islemHead;

		public LogStack LogKayitları { get; set; }

		public KutuphaneYonetim()
		{
			LogKayitlari = new Logstack();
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
			if (kitap.Durum == KitapDurumu.Musait)   // Kitap müsaitse ödünç verilir
				{
					kitap.Durum = KitapDurumu.OduncAlindi;
					kitap.OduncAlmaSayisi++;
					GenelLoglar.Push($"{DateTime.Now}: {kitap.Ad} ödünç alındı ({ogrenci.Ad})."); //Rezervasyon işlemi başarılı
					return "İşlem Başarılı: Kitap ödünç verildi.";
				}
		     else  // Kitap hali hazırda ödünç alınmışsa kullanıcı beklemeye alınır
				{
					kitap.RezervasyonSirasi.Enqueue(ogrenci);
					GenelLoglar.Push($"{DateTime.Now}: {kitap.Ad} için rezervasyon yapıldı ({ogrenci.Ad})."); // Rezervasyon işlemi başarılı
				    return $"Kitap Meşgul. Kuyruk Pozisyonu: {kitap.RezervasyonSirasi.Count}"; //Bekleme sırasında kaçıncı kişi olduğu yazdırılır
				}
			}
		public string KitapIadeAl(Kitap kitap)
		{
			GenelLoglar.Push($"{DateTime.Now}: {kitap.Ad} iade edildi."); // Alınan kitap geri iade edildi.

			 if (!kitap.RezervasyonSirasi.IsEmpty()) //Rezervasyon sırası doluysa:
			{
				Ogrenci siradaki = kitap.RezervasyonSirasi.Dequeue();
				kitap.OduncAlmaSayisi++;
				GenelLoglar.Push($"{DateTime.Now}: {kitap.Ad} otomatik olarak {siradaki.Ad} kişisine atandı."); //İade edilen kitabı almak için bekleyen varsa kitap otomatik olarak ona geçer.
            return $"Kitap İade Edildi ve Sıradaki Öğrenciye ({siradaki.Ad}) Atandı."; 
			}

			kitap.Durum = KitapDurumu.Musait;  //Rezervasyon sırasında bekleyen yoksa kitap müsait
			return "Kitap İade Edildi.";
		}
		public List<Kitap> GetEnSevilenKitaplar()  //En çok ödünç alınan kitaplar listelenir.
		{
			List<Kitap> liste = new List<Kitap>();
			KitapNode current = kitapHead;
			while (current != null) { liste.Add(current.Data); current = current.Next; }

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

			
			 LogKayitları.Push($"{DateTime.Now}: Sistem başlatıldı ve örnek veriler yüklendi."); 
		}

	}
	}
}