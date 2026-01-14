namespace KutuphaneYonetimi4
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            txtMail = new TextBox();
            txtSifre = new TextBox();
            btnGiris = new Button();
            label1 = new Label();
            label2 = new Label();
            lblKitapSozu = new Label();
            SuspendLayout();
            // 
            // txtMail
            // 
            txtMail.Location = new Point(623, 259);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(328, 27);
            txtMail.TabIndex = 0;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(623, 335);
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '*';
            txtSifre.Size = new Size(328, 27);
            txtSifre.TabIndex = 1;
            // 
            // btnGiris
            // 
            btnGiris.BackColor = Color.LawnGreen;
            btnGiris.ForeColor = Color.Green;
            btnGiris.Location = new Point(742, 413);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(94, 29);
            btnGiris.TabIndex = 2;
            btnGiris.Text = "Giriş";
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Click += btnGiris_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(533, 262);
            label1.Name = "label1";
            label1.Size = new Size(60, 20);
            label1.TabIndex = 3;
            label1.Text = "E-posta";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(554, 338);
            label2.Name = "label2";
            label2.Size = new Size(39, 20);
            label2.TabIndex = 4;
            label2.Text = "Şifre";
            // 
            // lblKitapSozu
            // 
            lblKitapSozu.AutoSize = true;
            lblKitapSozu.BackColor = SystemColors.GradientActiveCaption;
            lblKitapSozu.Font = new Font("Times New Roman", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            lblKitapSozu.Location = new Point(554, 114);
            lblKitapSozu.Name = "lblKitapSozu";
            lblKitapSozu.Size = new Size(422, 23);
            lblKitapSozu.TabIndex = 5;
            lblKitapSozu.Text = "Kitap, insanın cebinde taşıdığı bir bahçe gibidir...";
            lblKitapSozu.Click += lblKitapSozu_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1384, 534);
            Controls.Add(lblKitapSozu);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnGiris);
            Controls.Add(txtSifre);
            Controls.Add(txtMail);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMail;
        private TextBox txtSifre;
        private Button btnGiris;
        private Label label1;
        private Label label2;
        private Label lblKitapSozu;
    }
}
