namespace KutuphaneYonetimi4
{
    partial class PersonelForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PersonelForm));
            btnUyeIslemleri = new Button();
            btnKitapIslemleri = new Button();
            btnOduncIslemleri = new Button();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // btnUyeIslemleri
            // 
            btnUyeIslemleri.BackColor = Color.OliveDrab;
            btnUyeIslemleri.ForeColor = SystemColors.ButtonHighlight;
            btnUyeIslemleri.Location = new Point(307, 199);
            btnUyeIslemleri.Name = "btnUyeIslemleri";
            btnUyeIslemleri.Size = new Size(152, 79);
            btnUyeIslemleri.TabIndex = 0;
            btnUyeIslemleri.Text = "Üye İşlemleri";
            btnUyeIslemleri.UseVisualStyleBackColor = false;
            btnUyeIslemleri.Click += btnUyeIslemleri_Click;
            // 
            // btnKitapIslemleri
            // 
            btnKitapIslemleri.BackColor = Color.OliveDrab;
            btnKitapIslemleri.ForeColor = SystemColors.ButtonHighlight;
            btnKitapIslemleri.Location = new Point(607, 199);
            btnKitapIslemleri.Name = "btnKitapIslemleri";
            btnKitapIslemleri.Size = new Size(152, 79);
            btnKitapIslemleri.TabIndex = 1;
            btnKitapIslemleri.Text = "Kitap İşlemleri";
            btnKitapIslemleri.UseVisualStyleBackColor = false;
            btnKitapIslemleri.Click += btnKitapIslemleri_Click;
            // 
            // btnOduncIslemleri
            // 
            btnOduncIslemleri.BackColor = Color.OliveDrab;
            btnOduncIslemleri.ForeColor = SystemColors.ButtonHighlight;
            btnOduncIslemleri.Location = new Point(913, 199);
            btnOduncIslemleri.Name = "btnOduncIslemleri";
            btnOduncIslemleri.Size = new Size(152, 79);
            btnOduncIslemleri.TabIndex = 2;
            btnOduncIslemleri.Text = "Ödünç İşlemleri";
            btnOduncIslemleri.UseVisualStyleBackColor = false;
            btnOduncIslemleri.Click += btnOduncIslemleri_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(328, 78);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(98, 101);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.Location = new Point(638, 78);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(92, 101);
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackgroundImage = (Image)resources.GetObject("pictureBox3.BackgroundImage");
            pictureBox3.Location = new Point(935, 78);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(104, 101);
            pictureBox3.TabIndex = 5;
            pictureBox3.TabStop = false;
            // 
            // PersonelForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1348, 437);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(btnOduncIslemleri);
            Controls.Add(btnKitapIslemleri);
            Controls.Add(btnUyeIslemleri);
            Name = "PersonelForm";
            Text = "PersonelForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnUyeIslemleri;
        private Button btnKitapIslemleri;
        private Button btnOduncIslemleri;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
    }
}