namespace KutuphaneYonetimi4
{
    partial class UyeIslemForm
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
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            txtTel = new TextBox();
            txtMail = new TextBox();
            txtSifre = new TextBox();
            dtpUyelikTarihi = new DateTimePicker();
            btnUyeKaydet = new Button();
            label1 = new Label();
            label2 = new Label();
            Telefon = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            SuspendLayout();
            // 
            // txtAd
            // 
            txtAd.Location = new Point(464, 86);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(363, 27);
            txtAd.TabIndex = 0;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(464, 137);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(363, 27);
            txtSoyad.TabIndex = 1;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(464, 193);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(363, 27);
            txtTel.TabIndex = 2;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(464, 249);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(363, 27);
            txtMail.TabIndex = 3;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(464, 301);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(363, 27);
            txtSifre.TabIndex = 4;
            // 
            // dtpUyelikTarihi
            // 
            dtpUyelikTarihi.Location = new Point(464, 359);
            dtpUyelikTarihi.MinDate = new DateTime(1800, 1, 1, 0, 0, 0, 0);
            dtpUyelikTarihi.Name = "dtpUyelikTarihi";
            dtpUyelikTarihi.Size = new Size(363, 27);
            dtpUyelikTarihi.TabIndex = 5;
            // 
            // btnUyeKaydet
            // 
            btnUyeKaydet.BackColor = Color.GreenYellow;
            btnUyeKaydet.ForeColor = Color.DarkGreen;
            btnUyeKaydet.Location = new Point(602, 411);
            btnUyeKaydet.Name = "btnUyeKaydet";
            btnUyeKaydet.Size = new Size(94, 29);
            btnUyeKaydet.TabIndex = 6;
            btnUyeKaydet.Text = "Kaydet";
            btnUyeKaydet.UseVisualStyleBackColor = false;
            btnUyeKaydet.Click += btnUyeKaydet_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Teal;
            label1.Location = new Point(357, 89);
            label1.Name = "label1";
            label1.Size = new Size(28, 20);
            label1.TabIndex = 7;
            label1.Text = "Ad";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Teal;
            label2.Location = new Point(357, 140);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 8;
            label2.Text = "Soyad";
            // 
            // Telefon
            // 
            Telefon.AutoSize = true;
            Telefon.ForeColor = Color.Teal;
            Telefon.Location = new Point(357, 196);
            Telefon.Name = "Telefon";
            Telefon.Size = new Size(58, 20);
            Telefon.TabIndex = 9;
            Telefon.Text = "Telefon";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Teal;
            label4.Location = new Point(357, 252);
            label4.Name = "label4";
            label4.Size = new Size(60, 20);
            label4.TabIndex = 10;
            label4.Text = "E-posta";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.Teal;
            label5.Location = new Point(357, 304);
            label5.Name = "label5";
            label5.Size = new Size(39, 20);
            label5.TabIndex = 11;
            label5.Text = "Şifre";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.Teal;
            label6.Location = new Point(357, 364);
            label6.Name = "label6";
            label6.Size = new Size(40, 20);
            label6.TabIndex = 12;
            label6.Text = "Tarih";
            // 
            // UyeIslemForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            ClientSize = new Size(1385, 530);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(Telefon);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnUyeKaydet);
            Controls.Add(dtpUyelikTarihi);
            Controls.Add(txtSifre);
            Controls.Add(txtMail);
            Controls.Add(txtTel);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Name = "UyeIslemForm";
            Text = "UyeIslemForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAd;
        private TextBox txtSoyad;
        private TextBox txtTel;
        private TextBox txtMail;
        private TextBox txtSifre;
        private DateTimePicker dtpUyelikTarihi;
        private Button btnUyeKaydet;
        private Label label1;
        private Label label2;
        private Label Telefon;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}