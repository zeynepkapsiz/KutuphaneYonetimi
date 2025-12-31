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
            btnUyeIslemleri = new Button();
            btnKitapIslemleri = new Button();
            btnOduncIslemleri = new Button();
            SuspendLayout();
            // 
            // btnUyeIslemleri
            // 
            btnUyeIslemleri.Location = new Point(310, 233);
            btnUyeIslemleri.Name = "btnUyeIslemleri";
            btnUyeIslemleri.Size = new Size(152, 79);
            btnUyeIslemleri.TabIndex = 0;
            btnUyeIslemleri.Text = "Üye İşlemleri";
            btnUyeIslemleri.UseVisualStyleBackColor = true;
            btnUyeIslemleri.Click += btnUyeIslemleri_Click;
            // 
            // btnKitapIslemleri
            // 
            btnKitapIslemleri.Location = new Point(610, 233);
            btnKitapIslemleri.Name = "btnKitapIslemleri";
            btnKitapIslemleri.Size = new Size(152, 79);
            btnKitapIslemleri.TabIndex = 1;
            btnKitapIslemleri.Text = "Kitap İşlemleri";
            btnKitapIslemleri.UseVisualStyleBackColor = true;
            btnKitapIslemleri.Click += btnKitapIslemleri_Click;
            // 
            // btnOduncIslemleri
            // 
            btnOduncIslemleri.Location = new Point(916, 233);
            btnOduncIslemleri.Name = "btnOduncIslemleri";
            btnOduncIslemleri.Size = new Size(152, 79);
            btnOduncIslemleri.TabIndex = 2;
            btnOduncIslemleri.Text = "Ödünç İşlemleri";
            btnOduncIslemleri.UseVisualStyleBackColor = true;
            btnOduncIslemleri.Click += btnOduncIslemleri_Click;
            // 
            // PersonelForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1375, 529);
            Controls.Add(btnOduncIslemleri);
            Controls.Add(btnKitapIslemleri);
            Controls.Add(btnUyeIslemleri);
            Name = "PersonelForm";
            Text = "PersonelForm";
            ResumeLayout(false);
        }

        #endregion

        private Button btnUyeIslemleri;
        private Button btnKitapIslemleri;
        private Button btnOduncIslemleri;
    }
}