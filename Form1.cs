using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KutuphaneSistemi
{
    public partial class Form1 : Form
    {
        KutuphaneYonetim yonetim = VeriDeposu.Yonetim;

        Ogrenci girisYapanOgrenci;
        public Form1()
        {
            InitializeComponent();
        }

        public Form1(Ogrenci ogr)
        {
            InitializeComponent();
            girisYapanOgrenci = ogr;
        }

        private void buttonKitapEkle_Click(object sender, EventArgs e)
        {

            // Kutulardaki verileri al
            string ad = textBox_kitapAd.Text;
            string yazar = textBox_yazar.Text;
            string isbn = textBox_isbn.Text;
            string tur = textBox_tur.Text;

            //Boş mu diye kontrol et (Basit güvenlik)
            if (string.IsNullOrEmpty(ad) || string.IsNullOrEmpty(isbn))
            {
                MessageBox.Show("Lütfen en azından Kitap Adı ve ISBN giriniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (yonetim.KitapVarMi(isbn))
            {
                MessageBox.Show("Bu ISBN numarasına sahip bir kitap zaten ekli!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Ekleme yapma, metoddan çık
            }

            // Yeni bir kitap nesnesi oluştur
            // (Burada Kitap sınıfının yapısına göre parantez içini dolduruyoruz)
            Kitap yeniKitap = new Kitap(ad, yazar, isbn, tur);

            // Yönetim sınıfındaki listeye ekle
            yonetim.KitapEkle(yeniKitap);

            // Başarılı olduğunu log kutusuna yazdır
            listLoglar.Items.Add($"{DateTime.Now}: '{ad}' adlı kitap kütüphaneye eklendi.");

            //Kutuları temizle ki yeni kitap eklemeye hazır olsun
            textBox_kitapAd.Clear();
            textBox_yazar.Clear();
            textBox_isbn.Clear();
            textBox_tur.Clear();
        }


        private void buttonOgrEkle_Click(object sender, EventArgs e)
        {
            //Verileri al
            string ad = textBoxAd.Text;
            string no = textBoxNo.Text; // Sayı ise int.Parse(txtOgrenciNo.Text) yapabilirsin

            //Kontrol et
            if (string.IsNullOrEmpty(ad) || string.IsNullOrEmpty(no))
            {
                MessageBox.Show("Lütfen öğrenci bilgilerini eksiksiz giriniz.");
                return;
            }
            if (yonetim.OgrenciVarMi(no))
            {
                MessageBox.Show("Bu öğrenci numarasına sahip bir öğrenci zaten ekli!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Ekleme yapma, metoddan çık
            }

            //Öğrenciyi oluştur
            // (Ogrenci sınıfının yapısına göre burayı düzenle. Ad ve No aldığını varsayıyorum)

            Ogrenci yeniOgrenci = new Ogrenci(ad, no);

            //Listeye ekle
            yonetim.OgrenciEkle(yeniOgrenci);

            //Log ekranına yaz
            listLoglar.Items.Add($"{DateTime.Now.ToShortTimeString()} - ÜYE: {ad} ({no}) sisteme kaydedildi.");

            //Temizlik
            textBoxAd.Clear();
            textBoxNo.Clear();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Pencere başlığına öğrencinin adını yazalım
            if (girisYapanOgrenci != null)
            {
                this.Text = $"Kütüphane Sistemi - Hoşgeldin: {girisYapanOgrenci.Ad}";
                
            }
            HesabimBilgileriniGuncelle();

            // Kitapları ve Logları listele
            ListeleKitaplar();
            LoglariGuncelle();
            
        }

        // Kitapları ListBox'a dolduran metot
        private void ListeleKitaplar()
        {
            listBoxKitaplar.Items.Clear();

            // Kitapları diziden çekiyoruz
            Kitap[] kitaplar = yonetim.GetTumKitaplar();

            foreach (var k in kitaplar)
            {
                string durum = k.Durum == KitapDurumu.Musait ? "MÜSAİT" : "DOLU";

                // Bu formatı değiştirmeyelim, Ödünç Al butonu bu formata göre çalışıyor
                string bilgi = $"{k.Ad} - {k.Yazar} ({durum})";

                if (k.Durum == KitapDurumu.OduncAlindi)
                {
                    bilgi += $" [Sıra: {k.RezervasyonSirasi.Count}]";
                }

                // ÖNEMLİ DÜZELTME: Veriyi listLoglar'a DEĞİL, listBoxKitaplar'a ekliyoruz.
                listBoxKitaplar.Items.Add(bilgi);
            }
        }

        // Logları ListBox'a dolduran metot
        private void LoglariGuncelle()
        {
            listLoglar.Items.Clear(); // Senin formundaki log listbox ismi

            // LogStack sınıfında düzelttiğimiz dizi döndüren metodu kullanıyoruz
            string[] logs = yonetim.LogKayitlari.GetAllLogs();

            foreach (var log in logs)
            {
                listLoglar.Items.Add(log);
            }
        }
        private void tabKitap_Click(object sender, EventArgs e)
        {

        }

        private void buttonAra_Click(object sender, EventArgs e)
        {
            string arananMetin = textBox1.Text.Trim(); // TextBox ismin txtArama olmalı

            // Eğer kutu boşsa veya içindeki gri yazı duruyorsa listeyi sıfırla
            if (string.IsNullOrEmpty(arananMetin) || arananMetin == "Kitap ara")
            {
                ListeleKitaplar();
                return;
            }

            // Arama yap
            Kitap bulunan = yonetim.KitapAra(arananMetin);

            // Sonuçları yazdıracağımız kutuyu temizle
            listBoxKitaplar.Items.Clear();

            if (bulunan != null)
            {
                string durum = bulunan.Durum == KitapDurumu.Musait ? "MÜSAİT" : "DOLU";
                // Bulunan kitabı SOLDAKİ listeye ekle
                listBoxKitaplar.Items.Add($"{bulunan.Ad} - {bulunan.Yazar} ({durum})");
            }
            else
            {
                MessageBox.Show("Aradığınız kitap bulunamadı.");
                ListeleKitaplar(); // Bulamazsa eski listeyi geri getir
            }
        }

        private void buttonOduncAl_Click(object sender, EventArgs e)
        {
            if (listBoxKitaplar.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen işlem yapmak için listeden bir kitap seçiniz.");
                return;
            }


            // Bu yüzden işlem yaparken seçili satırdaki Kitap Adı'ndan gerçek kitabı bulalım.
            string seciliSatir = listBoxKitaplar.SelectedItem.ToString();
            // Satır formatımız: "Kitap Adı - Yazar (Durum)" şeklindeydi.
            // "-" işaretine kadar olan kısmı alırsak Kitap Adını buluruz.
            string kitapAdi = seciliSatir.Split('-')[0].Trim();

            // Kitabı isminden bul (Yönetim'deki KitapAra metodunu kullanıyoruz)
            Kitap secilenKitap = yonetim.KitapAra(kitapAdi);

            if (secilenKitap == null)
            {
                MessageBox.Show("Kitap bulunamadı (Sistem hatası).");
                return;
            }
            string sonuc = yonetim.KitapOduncVer(girisYapanOgrenci, secilenKitap);
            MessageBox.Show(sonuc);

            // Listeyi ve Logları güncelle
            ListeleKitaplar();
            LoglariGuncelle();
        }

        private void buttonIadeEt_Click(object sender, EventArgs e)
        {
            if (listBoxKitaplar.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen iade edilecek kitabı seçiniz.");
                return;
            }

            // Yine aynı yöntemle seçilen kitabı buluyoruz
            string seciliSatir = listBoxKitaplar.SelectedItem.ToString();
            string kitapAdi = seciliSatir.Split('-')[0].Trim();
            Kitap secilenKitap = yonetim.KitapAra(kitapAdi);

            // İade Mantığı
            if (secilenKitap.Durum == KitapDurumu.Musait)
            {
                MessageBox.Show("Bu kitap zaten kütüphanede, iade edilemez!");
                return;
            }

            string sonuc = yonetim.KitapIadeAl(secilenKitap);
            MessageBox.Show(sonuc);

            // Güncelle
            ListeleKitaplar();
            LoglariGuncelle();
        }

        private void buttonPopuler_Click(object sender, EventArgs e)
        {
            listIstatistikler.Items.Clear();

            // Yönetim sınıfından sıralı diziyi al
            Kitap[] populerler = yonetim.GetEnSevilenKitaplar();

            if (populerler == null || populerler.Length == 0)
            {
                listIstatistikler.Items.Add("Henüz veri yok.");
                return;
            }

            foreach (var k in populerler)
            {
                // Boş (null) kayıtları atla
                if (k != null)
                {
                    listIstatistikler.Items.Add($"{k.OduncAlmaSayisi} KEZ - {k.Ad}");
                }
            }
        }

        private void buttonCıkıs_Click(object sender, EventArgs e)
        {
            this.Close();

            // Giriş formunu tekrar aç (Program kapanmaz, başa döner)
            // Not: Application.Run(new GirisForm()) ile başlattığımız için
            // GirisForm aslında arkada gizli duruyor olabilir veya yeniden oluşturabiliriz.

            // En temiz yöntem:
            GirisForm giris = new GirisForm();
            giris.Show();
        }


        private void HesabimBilgileriniGuncelle()
        {
            if (girisYapanOgrenci != null)
            {
                lblOgrenciAd.Text = girisYapanOgrenci.Ad;
                lblOgrenciNo.Text = girisYapanOgrenci.Numara;
                lblKitapSayisi.Text = girisYapanOgrenci.AlinanKitapSayisi.ToString();
            }
            else
            {
                
                MessageBox.Show("HATA: Giriş yapan öğrenci verisi BOŞ (Null) geldi!");
                lblOgrenciAd.Text = "Veri Yok";
            }
        }

        private void tabHesap_Click(object sender, EventArgs e)
        {

        }
    }
}
