namespace KutuphaneSistemi
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            tabControl = new TabControl();
            tabKitap = new TabPage();
            buttonKitapEkle = new Button();
            textBox_tur = new TextBox();
            textBox_isbn = new TextBox();
            textBox_yazar = new TextBox();
            textBox_kitapAd = new TextBox();
            labelISBN = new Label();
            labelTur = new Label();
            labelYazar = new Label();
            labelKitapAd = new Label();
            tabOgrenci = new TabPage();
            buttonOgrEkle = new Button();
            textBoxNo = new TextBox();
            textBoxAd = new TextBox();
            labelNo = new Label();
            labelAd = new Label();
            tabKutuphane = new TabPage();
            buttonIadeEt = new Button();
            buttonOduncAl = new Button();
            buttonAra = new Button();
            textBox1 = new TextBox();
            labelKitaplar = new Label();
            listBoxKitaplar = new ListBox();
            tabIstatistik = new TabPage();
            buttonPopuler = new Button();
            listIstatistikler = new ListBox();
            label2 = new Label();
            tabHesap = new TabPage();
            lblKitapSayisi = new Label();
            lblBaslikKitap = new Label();
            lblOgrenciNo = new Label();
            lblBaslikNo = new Label();
            lblOgrenciAd = new Label();
            lblBaslikAd = new Label();
            label1 = new Label();
            buttonCikis = new Button();
            listLoglar = new ListBox();
            tabControl.SuspendLayout();
            tabKitap.SuspendLayout();
            tabOgrenci.SuspendLayout();
            tabKutuphane.SuspendLayout();
            tabIstatistik.SuspendLayout();
            tabHesap.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabKitap);
            tabControl.Controls.Add(tabOgrenci);
            tabControl.Controls.Add(tabKutuphane);
            tabControl.Controls.Add(tabIstatistik);
            tabControl.Controls.Add(tabHesap);
            tabControl.Location = new Point(3, 1);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1114, 434);
            tabControl.TabIndex = 0;
            // 
            // tabKitap
            // 
            tabKitap.BackgroundImage = (Image)resources.GetObject("tabKitap.BackgroundImage");
            tabKitap.Controls.Add(buttonKitapEkle);
            tabKitap.Controls.Add(textBox_tur);
            tabKitap.Controls.Add(textBox_isbn);
            tabKitap.Controls.Add(textBox_yazar);
            tabKitap.Controls.Add(textBox_kitapAd);
            tabKitap.Controls.Add(labelISBN);
            tabKitap.Controls.Add(labelTur);
            tabKitap.Controls.Add(labelYazar);
            tabKitap.Controls.Add(labelKitapAd);
            tabKitap.Location = new Point(4, 29);
            tabKitap.Name = "tabKitap";
            tabKitap.Padding = new Padding(3);
            tabKitap.Size = new Size(1106, 401);
            tabKitap.TabIndex = 0;
            tabKitap.Text = "Kitap Ekle";
            tabKitap.UseVisualStyleBackColor = true;
            tabKitap.Click += tabKitap_Click;
            // 
            // buttonKitapEkle
            // 
            buttonKitapEkle.BackColor = Color.DarkOliveGreen;
            buttonKitapEkle.Font = new Font("Book Antiqua", 13F, FontStyle.Bold);
            buttonKitapEkle.ForeColor = Color.White;
            buttonKitapEkle.Location = new Point(901, 255);
            buttonKitapEkle.Name = "buttonKitapEkle";
            buttonKitapEkle.Size = new Size(129, 46);
            buttonKitapEkle.TabIndex = 8;
            buttonKitapEkle.Text = " EKLE";
            buttonKitapEkle.UseVisualStyleBackColor = false;
            buttonKitapEkle.Click += buttonKitapEkle_Click;
            // 
            // textBox_tur
            // 
            textBox_tur.Location = new Point(199, 268);
            textBox_tur.Name = "textBox_tur";
            textBox_tur.Size = new Size(677, 27);
            textBox_tur.TabIndex = 7;
            // 
            // textBox_isbn
            // 
            textBox_isbn.Location = new Point(199, 211);
            textBox_isbn.Name = "textBox_isbn";
            textBox_isbn.Size = new Size(677, 27);
            textBox_isbn.TabIndex = 6;
            // 
            // textBox_yazar
            // 
            textBox_yazar.Location = new Point(199, 156);
            textBox_yazar.Name = "textBox_yazar";
            textBox_yazar.Size = new Size(677, 27);
            textBox_yazar.TabIndex = 5;
            // 
            // textBox_kitapAd
            // 
            textBox_kitapAd.Location = new Point(199, 104);
            textBox_kitapAd.Name = "textBox_kitapAd";
            textBox_kitapAd.Size = new Size(677, 27);
            textBox_kitapAd.TabIndex = 4;
            // 
            // labelISBN
            // 
            labelISBN.AutoSize = true;
            labelISBN.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelISBN.ForeColor = Color.White;
            labelISBN.Location = new Point(112, 211);
            labelISBN.Name = "labelISBN";
            labelISBN.Size = new Size(75, 28);
            labelISBN.TabIndex = 3;
            labelISBN.Text = "ISBN:";
            // 
            // labelTur
            // 
            labelTur.AutoSize = true;
            labelTur.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelTur.ForeColor = Color.White;
            labelTur.Location = new Point(122, 273);
            labelTur.Name = "labelTur";
            labelTur.Size = new Size(56, 28);
            labelTur.TabIndex = 2;
            labelTur.Text = "Tür:";
            // 
            // labelYazar
            // 
            labelYazar.AutoSize = true;
            labelYazar.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelYazar.ForeColor = Color.White;
            labelYazar.Location = new Point(99, 154);
            labelYazar.Name = "labelYazar";
            labelYazar.Size = new Size(78, 28);
            labelYazar.TabIndex = 1;
            labelYazar.Text = "Yazar:";
            // 
            // labelKitapAd
            // 
            labelKitapAd.AutoSize = true;
            labelKitapAd.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelKitapAd.ForeColor = Color.White;
            labelKitapAd.Location = new Point(56, 104);
            labelKitapAd.Name = "labelKitapAd";
            labelKitapAd.Size = new Size(124, 28);
            labelKitapAd.TabIndex = 0;
            labelKitapAd.Text = "Kitap Adı:";
            // 
            // tabOgrenci
            // 
            tabOgrenci.BackgroundImage = (Image)resources.GetObject("tabOgrenci.BackgroundImage");
            tabOgrenci.Controls.Add(buttonOgrEkle);
            tabOgrenci.Controls.Add(textBoxNo);
            tabOgrenci.Controls.Add(textBoxAd);
            tabOgrenci.Controls.Add(labelNo);
            tabOgrenci.Controls.Add(labelAd);
            tabOgrenci.Location = new Point(4, 29);
            tabOgrenci.Name = "tabOgrenci";
            tabOgrenci.Padding = new Padding(3);
            tabOgrenci.Size = new Size(1106, 401);
            tabOgrenci.TabIndex = 1;
            tabOgrenci.Text = "Öğrenci Ekle";
            tabOgrenci.UseVisualStyleBackColor = true;
            // 
            // buttonOgrEkle
            // 
            buttonOgrEkle.BackColor = Color.DarkOliveGreen;
            buttonOgrEkle.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            buttonOgrEkle.ForeColor = Color.White;
            buttonOgrEkle.Location = new Point(610, 284);
            buttonOgrEkle.Name = "buttonOgrEkle";
            buttonOgrEkle.Size = new Size(119, 46);
            buttonOgrEkle.TabIndex = 4;
            buttonOgrEkle.Text = "EKLE";
            buttonOgrEkle.UseVisualStyleBackColor = false;
            buttonOgrEkle.Click += buttonOgrEkle_Click;
            // 
            // textBoxNo
            // 
            textBoxNo.Location = new Point(389, 226);
            textBoxNo.Name = "textBoxNo";
            textBoxNo.Size = new Size(340, 27);
            textBoxNo.TabIndex = 3;
            // 
            // textBoxAd
            // 
            textBoxAd.Location = new Point(389, 167);
            textBoxAd.Name = "textBoxAd";
            textBoxAd.Size = new Size(340, 27);
            textBoxAd.TabIndex = 2;
            // 
            // labelNo
            // 
            labelNo.AutoSize = true;
            labelNo.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelNo.ForeColor = Color.White;
            labelNo.Location = new Point(275, 226);
            labelNo.Name = "labelNo";
            labelNo.Size = new Size(104, 28);
            labelNo.TabIndex = 1;
            labelNo.Text = "Numara:";
            // 
            // labelAd
            // 
            labelAd.AutoSize = true;
            labelAd.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelAd.ForeColor = Color.White;
            labelAd.Location = new Point(257, 167);
            labelAd.Name = "labelAd";
            labelAd.Size = new Size(124, 28);
            labelAd.TabIndex = 0;
            labelAd.Text = "Ad-Soyad:";
            // 
            // tabKutuphane
            // 
            tabKutuphane.BackgroundImage = (Image)resources.GetObject("tabKutuphane.BackgroundImage");
            tabKutuphane.Controls.Add(buttonIadeEt);
            tabKutuphane.Controls.Add(buttonOduncAl);
            tabKutuphane.Controls.Add(buttonAra);
            tabKutuphane.Controls.Add(textBox1);
            tabKutuphane.Controls.Add(labelKitaplar);
            tabKutuphane.Controls.Add(listBoxKitaplar);
            tabKutuphane.Location = new Point(4, 29);
            tabKutuphane.Name = "tabKutuphane";
            tabKutuphane.Padding = new Padding(3);
            tabKutuphane.Size = new Size(1106, 401);
            tabKutuphane.TabIndex = 2;
            tabKutuphane.Text = "Kütüphane&İşlemler";
            tabKutuphane.UseVisualStyleBackColor = true;
            // 
            // buttonIadeEt
            // 
            buttonIadeEt.BackColor = Color.Firebrick;
            buttonIadeEt.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            buttonIadeEt.ForeColor = Color.White;
            buttonIadeEt.Location = new Point(903, 321);
            buttonIadeEt.Name = "buttonIadeEt";
            buttonIadeEt.Size = new Size(197, 48);
            buttonIadeEt.TabIndex = 5;
            buttonIadeEt.Text = "İADE ET";
            buttonIadeEt.UseVisualStyleBackColor = false;
            buttonIadeEt.Click += buttonIadeEt_Click;
            // 
            // buttonOduncAl
            // 
            buttonOduncAl.BackColor = Color.DarkOliveGreen;
            buttonOduncAl.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            buttonOduncAl.ForeColor = Color.White;
            buttonOduncAl.Location = new Point(903, 251);
            buttonOduncAl.Name = "buttonOduncAl";
            buttonOduncAl.Size = new Size(197, 48);
            buttonOduncAl.TabIndex = 4;
            buttonOduncAl.Text = "ÖDÜNÇ AL";
            buttonOduncAl.UseVisualStyleBackColor = false;
            buttonOduncAl.Click += buttonOduncAl_Click;
            // 
            // buttonAra
            // 
            buttonAra.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            buttonAra.Location = new Point(969, 10);
            buttonAra.Name = "buttonAra";
            buttonAra.Size = new Size(94, 36);
            buttonAra.TabIndex = 3;
            buttonAra.Text = "ARA";
            buttonAra.UseVisualStyleBackColor = true;
            buttonAra.Click += buttonAra_Click;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Book Antiqua", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            textBox1.ForeColor = Color.Black;
            textBox1.Location = new Point(411, 17);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(537, 30);
            textBox1.TabIndex = 2;
            // 
            // labelKitaplar
            // 
            labelKitaplar.AutoSize = true;
            labelKitaplar.Font = new Font("Book Antiqua", 16.2F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 162);
            labelKitaplar.ForeColor = Color.White;
            labelKitaplar.Location = new Point(96, 3);
            labelKitaplar.Name = "labelKitaplar";
            labelKitaplar.Size = new Size(119, 32);
            labelKitaplar.TabIndex = 1;
            labelKitaplar.Text = "Kitaplar";
            // 
            // listBoxKitaplar
            // 
            listBoxKitaplar.BackColor = Color.Ivory;
            listBoxKitaplar.Font = new Font("Book Antiqua", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            listBoxKitaplar.ForeColor = Color.Black;
            listBoxKitaplar.FormattingEnabled = true;
            listBoxKitaplar.ItemHeight = 22;
            listBoxKitaplar.Location = new Point(0, 37);
            listBoxKitaplar.Name = "listBoxKitaplar";
            listBoxKitaplar.Size = new Size(405, 356);
            listBoxKitaplar.TabIndex = 0;
            // 
            // tabIstatistik
            // 
            tabIstatistik.BackgroundImage = (Image)resources.GetObject("tabIstatistik.BackgroundImage");
            tabIstatistik.Controls.Add(buttonPopuler);
            tabIstatistik.Controls.Add(listIstatistikler);
            tabIstatistik.Controls.Add(label2);
            tabIstatistik.Location = new Point(4, 29);
            tabIstatistik.Name = "tabIstatistik";
            tabIstatistik.Padding = new Padding(3);
            tabIstatistik.Size = new Size(1106, 401);
            tabIstatistik.TabIndex = 3;
            tabIstatistik.Text = "İstatistikler";
            tabIstatistik.UseVisualStyleBackColor = true;
            // 
            // buttonPopuler
            // 
            buttonPopuler.Font = new Font("Book Antiqua", 11F);
            buttonPopuler.Location = new Point(508, 15);
            buttonPopuler.Name = "buttonPopuler";
            buttonPopuler.Size = new Size(102, 35);
            buttonPopuler.TabIndex = 3;
            buttonPopuler.Text = "listele";
            buttonPopuler.UseVisualStyleBackColor = true;
            buttonPopuler.Click += buttonPopuler_Click;
            // 
            // listIstatistikler
            // 
            listIstatistikler.BackColor = Color.Ivory;
            listIstatistikler.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 162);
            listIstatistikler.ForeColor = Color.Black;
            listIstatistikler.FormattingEnabled = true;
            listIstatistikler.ItemHeight = 27;
            listIstatistikler.Location = new Point(0, 54);
            listIstatistikler.Name = "listIstatistikler";
            listIstatistikler.Size = new Size(502, 355);
            listIstatistikler.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.White;
            label2.Location = new Point(6, 15);
            label2.Name = "label2";
            label2.Size = new Size(505, 28);
            label2.TabIndex = 2;
            label2.Text = "Kullanıcılar arasında popüler kitapları listele:";
            // 
            // tabHesap
            // 
            tabHesap.BackgroundImage = (Image)resources.GetObject("tabHesap.BackgroundImage");
            tabHesap.Controls.Add(lblKitapSayisi);
            tabHesap.Controls.Add(lblBaslikKitap);
            tabHesap.Controls.Add(lblOgrenciNo);
            tabHesap.Controls.Add(lblBaslikNo);
            tabHesap.Controls.Add(lblOgrenciAd);
            tabHesap.Controls.Add(lblBaslikAd);
            tabHesap.Controls.Add(label1);
            tabHesap.Controls.Add(buttonCikis);
            tabHesap.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            tabHesap.ForeColor = Color.White;
            tabHesap.Location = new Point(4, 29);
            tabHesap.Name = "tabHesap";
            tabHesap.Padding = new Padding(3);
            tabHesap.Size = new Size(1106, 401);
            tabHesap.TabIndex = 4;
            tabHesap.Text = "Hesabım";
            tabHesap.UseVisualStyleBackColor = true;
            tabHesap.Click += tabHesap_Click;
            // 
            // lblKitapSayisi
            // 
            lblKitapSayisi.AutoSize = true;
            lblKitapSayisi.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblKitapSayisi.Location = new Point(524, 195);
            lblKitapSayisi.Name = "lblKitapSayisi";
            lblKitapSayisi.Size = new Size(30, 28);
            lblKitapSayisi.TabIndex = 7;
            lblKitapSayisi.Text = "...";
            // 
            // lblBaslikKitap
            // 
            lblBaslikKitap.AutoSize = true;
            lblBaslikKitap.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslikKitap.ForeColor = Color.White;
            lblBaslikKitap.Location = new Point(366, 195);
            lblBaslikKitap.Name = "lblBaslikKitap";
            lblBaslikKitap.Size = new Size(149, 28);
            lblBaslikKitap.TabIndex = 6;
            lblBaslikKitap.Text = "Kitap Sayısı:";
            // 
            // lblOgrenciNo
            // 
            lblOgrenciNo.AutoSize = true;
            lblOgrenciNo.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblOgrenciNo.Location = new Point(524, 138);
            lblOgrenciNo.Name = "lblOgrenciNo";
            lblOgrenciNo.Size = new Size(30, 28);
            lblOgrenciNo.TabIndex = 5;
            lblOgrenciNo.Text = "...";
            // 
            // lblBaslikNo
            // 
            lblBaslikNo.AutoSize = true;
            lblBaslikNo.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslikNo.ForeColor = Color.White;
            lblBaslikNo.Location = new Point(301, 138);
            lblBaslikNo.Name = "lblBaslikNo";
            lblBaslikNo.Size = new Size(213, 28);
            lblBaslikNo.TabIndex = 4;
            lblBaslikNo.Text = "Öğrenci Numarası:";
            // 
            // lblOgrenciAd
            // 
            lblOgrenciAd.AutoSize = true;
            lblOgrenciAd.Location = new Point(524, 90);
            lblOgrenciAd.Name = "lblOgrenciAd";
            lblOgrenciAd.Size = new Size(30, 28);
            lblOgrenciAd.TabIndex = 3;
            lblOgrenciAd.Text = "...";
            // 
            // lblBaslikAd
            // 
            lblBaslikAd.AutoSize = true;
            lblBaslikAd.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslikAd.ForeColor = Color.White;
            lblBaslikAd.Location = new Point(359, 90);
            lblBaslikAd.Name = "lblBaslikAd";
            lblBaslikAd.Size = new Size(149, 28);
            lblBaslikAd.TabIndex = 2;
            lblBaslikAd.Text = "Öğrenci Adı:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Book Antiqua", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.White;
            label1.Location = new Point(434, 29);
            label1.Name = "label1";
            label1.Size = new Size(151, 32);
            label1.TabIndex = 1;
            label1.Text = "HESABIM";
            // 
            // buttonCikis
            // 
            buttonCikis.BackColor = Color.DarkRed;
            buttonCikis.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            buttonCikis.ForeColor = Color.White;
            buttonCikis.Location = new Point(918, 320);
            buttonCikis.Name = "buttonCikis";
            buttonCikis.Size = new Size(179, 65);
            buttonCikis.TabIndex = 0;
            buttonCikis.Text = "ÇIKIŞ YAP";
            buttonCikis.UseVisualStyleBackColor = false;
            buttonCikis.Click += buttonCıkıs_Click;
            // 
            // listLoglar
            // 
            listLoglar.BackColor = Color.Ivory;
            listLoglar.FormattingEnabled = true;
            listLoglar.Location = new Point(3, 434);
            listLoglar.Name = "listLoglar";
            listLoglar.Size = new Size(1114, 224);
            listLoglar.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1116, 617);
            Controls.Add(listLoglar);
            Controls.Add(tabControl);
            Name = "Form1";
            Text = "Form1";
            tabControl.ResumeLayout(false);
            tabKitap.ResumeLayout(false);
            tabKitap.PerformLayout();
            tabOgrenci.ResumeLayout(false);
            tabOgrenci.PerformLayout();
            tabKutuphane.ResumeLayout(false);
            tabKutuphane.PerformLayout();
            tabIstatistik.ResumeLayout(false);
            tabIstatistik.PerformLayout();
            tabHesap.ResumeLayout(false);
            tabHesap.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl;
        private TabPage tabKitap;
        private TextBox textBox_kitapAd;
        private Label labelISBN;
        private Label labelTur;
        private Label labelYazar;
        private Label labelKitapAd;
        private TabPage tabOgrenci;
        private ListBox listLoglar;
        private Button buttonKitapEkle;
        private TextBox textBox_tur;
        private TextBox textBox_isbn;
        private TextBox textBox_yazar;
        private TextBox textBoxNo;
        private TextBox textBoxAd;
        private Label labelNo;
        private Label labelAd;
        private Button buttonOgrEkle;
        private TabPage tabKutuphane;
        private TabPage tabIstatistik;
        private ListBox listBoxKitaplar;
        private Button buttonAra;
        private TextBox textBox1;
        private Label labelKitaplar;
        private Button buttonIadeEt;
        private Button buttonOduncAl;
        private ListBox listIstatistikler;
        private Button buttonPopuler;
        private Label label2;
        private TabPage tabHesap;
        private Button buttonCikis;
        private Label label1;
        private Label lblKitapSayisi;
        private Label lblBaslikKitap;
        private Label lblOgrenciNo;
        private Label lblBaslikNo;
        private Label lblOgrenciAd;
        private Label lblBaslikAd;
    }
}