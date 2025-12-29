namespace KutuphaneSistemi
{
    partial class GirisForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GirisForm));
            labelogrenci_ad = new Label();
            labelogrenci_numara = new Label();
            textBox_ogrAd = new TextBox();
            textBox_ogrNumara = new TextBox();
            label_baslık = new Label();
            buttonGiris = new Button();
            buttonKayıtOl = new Button();
            labelKayıt = new Label();
            SuspendLayout();
            // 
            // labelogrenci_ad
            // 
            labelogrenci_ad.AutoSize = true;
            labelogrenci_ad.BackColor = Color.DarkRed;
            labelogrenci_ad.Font = new Font("Book Antiqua", 13F, FontStyle.Bold);
            labelogrenci_ad.ForeColor = Color.White;
            labelogrenci_ad.Location = new Point(285, 261);
            labelogrenci_ad.Name = "labelogrenci_ad";
            labelogrenci_ad.Size = new Size(141, 27);
            labelogrenci_ad.TabIndex = 0;
            labelogrenci_ad.Text = "Öğrenci Adı:";
            // 
            // labelogrenci_numara
            // 
            labelogrenci_numara.AutoSize = true;
            labelogrenci_numara.BackColor = Color.DarkRed;
            labelogrenci_numara.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelogrenci_numara.ForeColor = Color.White;
            labelogrenci_numara.Location = new Point(213, 312);
            labelogrenci_numara.Name = "labelogrenci_numara";
            labelogrenci_numara.Size = new Size(213, 28);
            labelogrenci_numara.TabIndex = 1;
            labelogrenci_numara.Text = "Öğrenci Numarası:";
            // 
            // textBox_ogrAd
            // 
            textBox_ogrAd.Location = new Point(432, 261);
            textBox_ogrAd.Name = "textBox_ogrAd";
            textBox_ogrAd.Size = new Size(331, 27);
            textBox_ogrAd.TabIndex = 2;
            // 
            // textBox_ogrNumara
            // 
            textBox_ogrNumara.Location = new Point(432, 314);
            textBox_ogrNumara.Name = "textBox_ogrNumara";
            textBox_ogrNumara.Size = new Size(331, 27);
            textBox_ogrNumara.TabIndex = 3;
            // 
            // label_baslık
            // 
            label_baslık.AutoSize = true;
            label_baslık.BackColor = Color.Transparent;
            label_baslık.Font = new Font("Book Antiqua", 25.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label_baslık.ForeColor = Color.White;
            label_baslık.Location = new Point(458, 166);
            label_baslık.Name = "label_baslık";
            label_baslık.Size = new Size(258, 51);
            label_baslık.TabIndex = 4;
            label_baslık.Text = "Hoşgeldiniz";
            // 
            // buttonGiris
            // 
            buttonGiris.BackColor = Color.DarkRed;
            buttonGiris.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            buttonGiris.ForeColor = Color.White;
            buttonGiris.Location = new Point(506, 370);
            buttonGiris.Name = "buttonGiris";
            buttonGiris.Size = new Size(163, 62);
            buttonGiris.TabIndex = 5;
            buttonGiris.Text = "GİRİŞ YAP";
            buttonGiris.UseVisualStyleBackColor = false;
            buttonGiris.Click += buttonGiris_Click;
            // 
            // buttonKayıtOl
            // 
            buttonKayıtOl.BackColor = Color.Transparent;
            buttonKayıtOl.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            buttonKayıtOl.ForeColor = Color.DarkRed;
            buttonKayıtOl.Location = new Point(665, 552);
            buttonKayıtOl.Name = "buttonKayıtOl";
            buttonKayıtOl.Size = new Size(139, 40);
            buttonKayıtOl.TabIndex = 6;
            buttonKayıtOl.Text = "KAYIT OL";
            buttonKayıtOl.UseVisualStyleBackColor = false;
            buttonKayıtOl.Click += buttonKayıtOl_Click;
            // 
            // labelKayıt
            // 
            labelKayıt.AutoSize = true;
            labelKayıt.BackColor = Color.Transparent;
            labelKayıt.Font = new Font("Book Antiqua", 13.2000008F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 162);
            labelKayıt.ForeColor = Color.White;
            labelKayıt.Location = new Point(390, 559);
            labelKayıt.Name = "labelKayıt";
            labelKayıt.Size = new Size(269, 28);
            labelKayıt.TabIndex = 7;
            labelKayıt.Text = "Henüz hesabın yok mu?";
            // 
            // GirisForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkRed;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1144, 633);
            Controls.Add(labelKayıt);
            Controls.Add(buttonKayıtOl);
            Controls.Add(buttonGiris);
            Controls.Add(label_baslık);
            Controls.Add(textBox_ogrNumara);
            Controls.Add(textBox_ogrAd);
            Controls.Add(labelogrenci_numara);
            Controls.Add(labelogrenci_ad);
            Name = "GirisForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelogrenci_ad;
        private Label labelogrenci_numara;
        private TextBox textBox_ogrAd;
        private TextBox textBox_ogrNumara;
        private Label label_baslık;
        private Button buttonGiris;
        private Button buttonKayıtOl;
        private Label labelKayıt;
    }
}
