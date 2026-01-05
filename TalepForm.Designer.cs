namespace KutuphaneYonetimi4
{
    partial class TalepForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TalepForm));
            txtKitap = new TextBox();
            txtYazar = new TextBox();
            btnGonder = new Button();
            label1 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtKitap
            // 
            txtKitap.Location = new Point(135, 169);
            txtKitap.Name = "txtKitap";
            txtKitap.Size = new Size(222, 27);
            txtKitap.TabIndex = 0;
            // 
            // txtYazar
            // 
            txtYazar.Location = new Point(135, 230);
            txtYazar.Name = "txtYazar";
            txtYazar.Size = new Size(222, 27);
            txtYazar.TabIndex = 1;
            // 
            // btnGonder
            // 
            btnGonder.BackColor = Color.OliveDrab;
            btnGonder.ForeColor = SystemColors.ButtonHighlight;
            btnGonder.Location = new Point(177, 297);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(132, 29);
            btnGonder.TabIndex = 2;
            btnGonder.Text = "Talep Oluştur";
            btnGonder.UseVisualStyleBackColor = false;
            btnGonder.Click += btnGonder_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.DarkOliveGreen;
            label1.Location = new Point(32, 172);
            label1.Name = "label1";
            label1.Size = new Size(71, 20);
            label1.TabIndex = 3;
            label1.Text = "Kitap Adı";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.DarkOliveGreen;
            label2.Location = new Point(32, 233);
            label2.Name = "label2";
            label2.Size = new Size(71, 20);
            label2.TabIndex = 4;
            label2.Text = "Yazar Adı";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(193, 40);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(97, 98);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // TalepForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(465, 383);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnGonder);
            Controls.Add(txtYazar);
            Controls.Add(txtKitap);
            Name = "TalepForm";
            Text = "TalepForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtKitap;
        private TextBox txtYazar;
        private Button btnGonder;
        private Label label1;
        private Label label2;
        private PictureBox pictureBox1;
    }
}