namespace KutuphaneSistemi
{
    public partial class GirisForm : Form
    {
        public GirisForm()
        {
            InitializeComponent();
        }

        private void buttonGiris_Click(object sender, EventArgs e)
        {

            //Boþ mu diye kontrol et
            if (string.IsNullOrEmpty(textBox_ogrAd.Text) || string.IsNullOrEmpty(textBox_ogrNumara.Text))
            {
                MessageBox.Show("Lütfen adýnýzý ve numaranýzý giriniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Ogrenci girisYapan = VeriDeposu.Yonetim.OgrenciBul(textBox_ogrNumara.Text);
            // Ana Formu (Form1) oluþtur
            if (girisYapan != null)
            {
                // Öðrenciyi bulduysak Form1'e gönderiyoruz
                Form1 anaForm = new Form1(girisYapan);
                anaForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kayýt bulunamadý! Lütfen kayýt olun.");
            }

        }

        private void buttonKayýtOl_Click(object sender, EventArgs e)
        {
            string yeniAd = textBox_ogrAd.Text;
            string yeniNo = textBox_ogrNumara.Text;

            // Basit doðrulama
            if (string.IsNullOrEmpty(yeniAd) || string.IsNullOrEmpty(yeniNo))
            {
                MessageBox.Show("Bilgileri eksiksiz giriniz.");
                return;
            }

            // Ayný numara var mý kontrol et
            if (VeriDeposu.Yonetim.OgrenciBul(yeniNo) != null)
            {
                MessageBox.Show("Bu numara zaten kayýtlý!");
                return;
            }

            // Yeni öðrenci oluþtur ve GLOBAL listeye ekle
            Ogrenci yeniOgrenci = new Ogrenci(yeniAd, yeniNo);

            //Baðlý listenin sonuna ekle
            VeriDeposu.Yonetim.OgrenciEkle(yeniOgrenci);
            //Yeni kayýt olan kullanýcý otomatik Form1'e yönlendirilir
            MessageBox.Show("Kayýt Baþarýlý! Sisteme yönlendiriliyorsunuz...");

            Form1 anaForm = new Form1(yeniOgrenci);
            anaForm.Show();
            this.Hide();
        }
    }
}
