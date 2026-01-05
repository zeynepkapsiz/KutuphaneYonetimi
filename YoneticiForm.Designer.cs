namespace KutuphaneYonetimi4
{
    partial class YoneticiForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(YoneticiForm));
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            dgvGecikenler = new DataGridView();
            tabPage2 = new TabPage();
            dgvTurler = new DataGridView();
            tabPage3 = new TabPage();
            dgvTalepler = new DataGridView();
            tabPage4 = new TabPage();
            dgvAylikRapor = new DataGridView();
            tabPage5 = new TabPage();
            dgvKullanicilar = new DataGridView();
            btnSil = new Button();
            btnKaydet = new Button();
            cmbRol = new ComboBox();
            txtSifre = new TextBox();
            txtMail = new TextBox();
            txtTel = new TextBox();
            txtSoyad = new TextBox();
            txtAd = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            pictureBox1 = new PictureBox();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGecikenler).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTurler).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTalepler).BeginInit();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAylikRapor).BeginInit();
            tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Controls.Add(tabPage5);
            tabControl1.Location = new Point(1, 2);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(725, 436);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.Azure;
            tabPage1.Controls.Add(label7);
            tabPage1.Controls.Add(dgvGecikenler);
            tabPage1.ForeColor = Color.Teal;
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(717, 403);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Geciken Kitaplar";
            // 
            // dgvGecikenler
            // 
            dgvGecikenler.BackgroundColor = SystemColors.GradientActiveCaption;
            dgvGecikenler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGecikenler.Location = new Point(140, 78);
            dgvGecikenler.Name = "dgvGecikenler";
            dgvGecikenler.RowHeadersWidth = 51;
            dgvGecikenler.Size = new Size(427, 273);
            dgvGecikenler.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.Azure;
            tabPage2.Controls.Add(label8);
            tabPage2.Controls.Add(dgvTurler);
            tabPage2.ForeColor = Color.Teal;
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(717, 403);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Tür İstatistikleri";
            // 
            // dgvTurler
            // 
            dgvTurler.BackgroundColor = SystemColors.GradientActiveCaption;
            dgvTurler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTurler.Location = new Point(143, 81);
            dgvTurler.Name = "dgvTurler";
            dgvTurler.RowHeadersWidth = 51;
            dgvTurler.Size = new Size(420, 260);
            dgvTurler.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.Azure;
            tabPage3.Controls.Add(label9);
            tabPage3.Controls.Add(dgvTalepler);
            tabPage3.ForeColor = Color.Teal;
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(717, 403);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Kitap Talepleri";
            // 
            // dgvTalepler
            // 
            dgvTalepler.BackgroundColor = SystemColors.GradientActiveCaption;
            dgvTalepler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTalepler.Location = new Point(149, 81);
            dgvTalepler.Name = "dgvTalepler";
            dgvTalepler.RowHeadersWidth = 51;
            dgvTalepler.Size = new Size(417, 258);
            dgvTalepler.TabIndex = 0;
            // 
            // tabPage4
            // 
            tabPage4.BackColor = Color.Azure;
            tabPage4.Controls.Add(label10);
            tabPage4.Controls.Add(dgvAylikRapor);
            tabPage4.ForeColor = Color.Teal;
            tabPage4.Location = new Point(4, 29);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(717, 403);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Aylık Rapor";
            // 
            // dgvAylikRapor
            // 
            dgvAylikRapor.BackgroundColor = SystemColors.GradientActiveCaption;
            dgvAylikRapor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAylikRapor.Location = new Point(129, 69);
            dgvAylikRapor.Name = "dgvAylikRapor";
            dgvAylikRapor.RowHeadersWidth = 51;
            dgvAylikRapor.Size = new Size(432, 270);
            dgvAylikRapor.TabIndex = 0;
            // 
            // tabPage5
            // 
            tabPage5.BackColor = Color.Azure;
            tabPage5.Controls.Add(pictureBox1);
            tabPage5.Controls.Add(label11);
            tabPage5.Controls.Add(dgvKullanicilar);
            tabPage5.Controls.Add(btnSil);
            tabPage5.Controls.Add(btnKaydet);
            tabPage5.Controls.Add(cmbRol);
            tabPage5.Controls.Add(txtSifre);
            tabPage5.Controls.Add(txtMail);
            tabPage5.Controls.Add(txtTel);
            tabPage5.Controls.Add(txtSoyad);
            tabPage5.Controls.Add(txtAd);
            tabPage5.Controls.Add(label6);
            tabPage5.Controls.Add(label5);
            tabPage5.Controls.Add(label4);
            tabPage5.Controls.Add(label3);
            tabPage5.Controls.Add(label2);
            tabPage5.Controls.Add(label1);
            tabPage5.ForeColor = Color.Teal;
            tabPage5.Location = new Point(4, 29);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(3);
            tabPage5.Size = new Size(717, 403);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Yeni Kullanıcı Tanımla";
            tabPage5.Click += tabPage5_Click;
            // 
            // dgvKullanicilar
            // 
            dgvKullanicilar.BackgroundColor = SystemColors.GradientActiveCaption;
            dgvKullanicilar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKullanicilar.GridColor = SystemColors.GradientActiveCaption;
            dgvKullanicilar.Location = new Point(381, 79);
            dgvKullanicilar.Name = "dgvKullanicilar";
            dgvKullanicilar.RowHeadersWidth = 51;
            dgvKullanicilar.Size = new Size(300, 287);
            dgvKullanicilar.TabIndex = 14;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.OrangeRed;
            btnSil.ForeColor = Color.Maroon;
            btnSil.Location = new Point(242, 337);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(94, 29);
            btnSil.TabIndex = 13;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.LightGreen;
            btnKaydet.ForeColor = Color.Green;
            btnKaydet.Location = new Point(115, 337);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(94, 29);
            btnKaydet.TabIndex = 12;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // cmbRol
            // 
            cmbRol.FormattingEnabled = true;
            cmbRol.Items.AddRange(new object[] { "Kullanıcı", "Personel", "Yönetici" });
            cmbRol.Location = new Point(115, 288);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(221, 28);
            cmbRol.TabIndex = 11;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(115, 244);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(221, 27);
            txtSifre.TabIndex = 10;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(115, 205);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(221, 27);
            txtMail.TabIndex = 9;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(115, 160);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(221, 27);
            txtTel.TabIndex = 8;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(115, 118);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(221, 27);
            txtSoyad.TabIndex = 7;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(115, 79);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(221, 27);
            txtAd.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(52, 291);
            label6.Name = "label6";
            label6.Size = new Size(31, 20);
            label6.TabIndex = 5;
            label6.Text = "Rol";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(44, 247);
            label5.Name = "label5";
            label5.Size = new Size(39, 20);
            label5.TabIndex = 4;
            label5.Text = "Şifre";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 208);
            label4.Name = "label4";
            label4.Size = new Size(60, 20);
            label4.TabIndex = 3;
            label4.Text = "E-posta";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 163);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 2;
            label3.Text = "Telefon";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(33, 121);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 1;
            label2.Text = "Soyad";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(55, 82);
            label1.Name = "label1";
            label1.Size = new Size(28, 20);
            label1.TabIndex = 0;
            label1.Text = "Ad";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(140, 43);
            label7.Name = "label7";
            label7.Size = new Size(167, 20);
            label7.TabIndex = 1;
            label7.Text = "Teslimi Geciken Kitaplar";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(143, 46);
            label8.Name = "label8";
            label8.Size = new Size(157, 20);
            label8.TabIndex = 2;
            label8.Text = "Türler ve Kitap Sayıları";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(149, 42);
            label9.Name = "label9";
            label9.Size = new Size(228, 20);
            label9.TabIndex = 2;
            label9.Text = "Okuyucuların Talep Ettiği Kitaplar";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(129, 32);
            label10.Name = "label10";
            label10.Size = new Size(141, 20);
            label10.TabIndex = 1;
            label10.Text = "Aylık Kitap Dağılımı";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.ForeColor = Color.DarkOliveGreen;
            label11.Location = new Point(115, 28);
            label11.Name = "label11";
            label11.Size = new Size(151, 20);
            label11.TabIndex = 15;
            label11.Text = "Yeni Kullanıcı Tanımla";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(44, 14);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(49, 45);
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            // 
            // YoneticiForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            ClientSize = new Size(724, 439);
            Controls.Add(tabControl1);
            Name = "YoneticiForm";
            Text = "YoneticiForm";
            Load += YoneticiForm_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGecikenler).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTurler).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTalepler).EndInit();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAylikRapor).EndInit();
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilar).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private DataGridView dgvGecikenler;
        private DataGridView dgvTurler;
        private TabPage tabPage3;
        private DataGridView dgvTalepler;
        private TabPage tabPage4;
        private DataGridView dgvAylikRapor;
        private TabPage tabPage5;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label6;
        private ComboBox cmbRol;
        private TextBox txtSifre;
        private TextBox txtMail;
        private TextBox txtTel;
        private TextBox txtSoyad;
        private TextBox txtAd;
        private Button btnSil;
        private Button btnKaydet;
        private DataGridView dgvKullanicilar;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private PictureBox pictureBox1;
        private Label label11;
    }
}