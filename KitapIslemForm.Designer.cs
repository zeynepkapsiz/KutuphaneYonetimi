namespace KutuphaneYonetimi4
{
    partial class KitapIslemForm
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
            txtISBN = new TextBox();
            txtKitapAdi = new TextBox();
            txtYazarAdi = new TextBox();
            txtYayinevi = new TextBox();
            txtBasimYili = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            cmbKitapTuru = new ComboBox();
            label6 = new Label();
            label7 = new Label();
            txtStokAdedi = new TextBox();
            btnKaydet = new Button();
            dgvKitaplar = new DataGridView();
            label8 = new Label();
            txtSilISBN = new TextBox();
            btnSil = new Button();
            btnListele = new Button();
            label9 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvKitaplar).BeginInit();
            SuspendLayout();
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(203, 54);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(329, 27);
            txtISBN.TabIndex = 0;
            // 
            // txtKitapAdi
            // 
            txtKitapAdi.Location = new Point(203, 109);
            txtKitapAdi.Name = "txtKitapAdi";
            txtKitapAdi.Size = new Size(329, 27);
            txtKitapAdi.TabIndex = 1;
            // 
            // txtYazarAdi
            // 
            txtYazarAdi.Location = new Point(203, 169);
            txtYazarAdi.Name = "txtYazarAdi";
            txtYazarAdi.Size = new Size(329, 27);
            txtYazarAdi.TabIndex = 2;
            // 
            // txtYayinevi
            // 
            txtYayinevi.Location = new Point(203, 228);
            txtYayinevi.Name = "txtYayinevi";
            txtYayinevi.Size = new Size(329, 27);
            txtYayinevi.TabIndex = 3;
            // 
            // txtBasimYili
            // 
            txtBasimYili.Location = new Point(203, 342);
            txtBasimYili.Name = "txtBasimYili";
            txtBasimYili.Size = new Size(329, 27);
            txtBasimYili.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(81, 57);
            label1.Name = "label1";
            label1.Size = new Size(41, 20);
            label1.TabIndex = 5;
            label1.Text = "ISBN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(81, 112);
            label2.Name = "label2";
            label2.Size = new Size(71, 20);
            label2.TabIndex = 6;
            label2.Text = "Kitap Adı";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(81, 172);
            label3.Name = "label3";
            label3.Size = new Size(71, 20);
            label3.TabIndex = 7;
            label3.Text = "Yazar Adı";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(81, 231);
            label4.Name = "label4";
            label4.Size = new Size(62, 20);
            label4.TabIndex = 8;
            label4.Text = "Yayınevi";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(81, 345);
            label5.Name = "label5";
            label5.Size = new Size(73, 20);
            label5.TabIndex = 9;
            label5.Text = "Basım Yılı";
            // 
            // cmbKitapTuru
            // 
            cmbKitapTuru.FormattingEnabled = true;
            cmbKitapTuru.Items.AddRange(new object[] { "Aşk Romanı", "Anı ", "Bilim Kurgu", "Biyografi", "Deneme", "Destan", "Efsane", "Eleştiri", "Fabl", "Fantastik", "Gezi Yazısı", "Günlük ", "Hikâye", "Macera ", "Makale", "Masal", "Otobiyografi", "Polisiye", "Psikoloji", "Roman", "Söyleşi", "Şiir", "Tarih", "Tiyatro" });
            cmbKitapTuru.Location = new Point(203, 283);
            cmbKitapTuru.Name = "cmbKitapTuru";
            cmbKitapTuru.Size = new Size(329, 28);
            cmbKitapTuru.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(81, 286);
            label6.Name = "label6";
            label6.Size = new Size(77, 20);
            label6.TabIndex = 11;
            label6.Text = "Kitap Türü";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(81, 399);
            label7.Name = "label7";
            label7.Size = new Size(82, 20);
            label7.TabIndex = 13;
            label7.Text = "Stok Adedi";
            // 
            // txtStokAdedi
            // 
            txtStokAdedi.Location = new Point(203, 396);
            txtStokAdedi.Name = "txtStokAdedi";
            txtStokAdedi.Size = new Size(329, 27);
            txtStokAdedi.TabIndex = 12;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.LawnGreen;
            btnKaydet.ForeColor = Color.Green;
            btnKaydet.Location = new Point(234, 450);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(94, 29);
            btnKaydet.TabIndex = 14;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // dgvKitaplar
            // 
            dgvKitaplar.BackgroundColor = SystemColors.GradientActiveCaption;
            dgvKitaplar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKitaplar.GridColor = SystemColors.GradientActiveCaption;
            dgvKitaplar.Location = new Point(630, 54);
            dgvKitaplar.Name = "dgvKitaplar";
            dgvKitaplar.RowHeadersWidth = 51;
            dgvKitaplar.Size = new Size(676, 301);
            dgvKitaplar.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(769, 402);
            label8.Name = "label8";
            label8.Size = new Size(41, 20);
            label8.TabIndex = 17;
            label8.Text = "ISBN";
            // 
            // txtSilISBN
            // 
            txtSilISBN.Location = new Point(850, 399);
            txtSilISBN.Name = "txtSilISBN";
            txtSilISBN.Size = new Size(329, 27);
            txtSilISBN.TabIndex = 16;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.OrangeRed;
            btnSil.ForeColor = Color.Maroon;
            btnSil.Location = new Point(955, 450);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(94, 29);
            btnSil.TabIndex = 18;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // btnListele
            // 
            btnListele.ForeColor = Color.Teal;
            btnListele.Location = new Point(406, 450);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(94, 29);
            btnListele.TabIndex = 19;
            btnListele.Text = "Listele";
            btnListele.UseVisualStyleBackColor = true;
            btnListele.Click += btnListele_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(16, 18);
            label9.Name = "label9";
            label9.Size = new Size(106, 20);
            label9.TabIndex = 20;
            label9.Text = "Yeni Kitap Ekle";
            // 
            // KitapIslemForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            ClientSize = new Size(1379, 527);
            Controls.Add(label9);
            Controls.Add(btnListele);
            Controls.Add(btnSil);
            Controls.Add(label8);
            Controls.Add(txtSilISBN);
            Controls.Add(dgvKitaplar);
            Controls.Add(btnKaydet);
            Controls.Add(label7);
            Controls.Add(txtStokAdedi);
            Controls.Add(label6);
            Controls.Add(cmbKitapTuru);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtBasimYili);
            Controls.Add(txtYayinevi);
            Controls.Add(txtYazarAdi);
            Controls.Add(txtKitapAdi);
            Controls.Add(txtISBN);
            Name = "KitapIslemForm";
            Text = "KitapIslemForm";
            ((System.ComponentModel.ISupportInitialize)dgvKitaplar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtISBN;
        private TextBox txtKitapAdi;
        private TextBox txtYazarAdi;
        private TextBox txtYayinevi;
        private TextBox txtBasimYili;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private ComboBox cmbKitapTuru;
        private Label label6;
        private Label label7;
        private TextBox txtStokAdedi;
        private Button btnKaydet;
        private DataGridView dgvKitaplar;
        private Label label8;
        private TextBox txtSilISBN;
        private Button btnSil;
        private Button btnListele;
        private Label label9;
    }
}