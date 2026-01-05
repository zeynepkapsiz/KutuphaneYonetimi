namespace KutuphaneYonetimi4
{
    partial class KullaniciForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KullaniciForm));
            dgvUzerimdekiler = new DataGridView();
            btnTalepAc = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvUzerimdekiler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // dgvUzerimdekiler
            // 
            dgvUzerimdekiler.BackgroundColor = SystemColors.GradientActiveCaption;
            dgvUzerimdekiler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUzerimdekiler.Location = new Point(95, 54);
            dgvUzerimdekiler.Name = "dgvUzerimdekiler";
            dgvUzerimdekiler.RowHeadersWidth = 51;
            dgvUzerimdekiler.Size = new Size(874, 282);
            dgvUzerimdekiler.TabIndex = 0;
            // 
            // btnTalepAc
            // 
            btnTalepAc.BackColor = Color.White;
            btnTalepAc.ForeColor = Color.DarkOliveGreen;
            btnTalepAc.Location = new Point(1076, 63);
            btnTalepAc.Name = "btnTalepAc";
            btnTalepAc.Size = new Size(170, 29);
            btnTalepAc.TabIndex = 2;
            btnTalepAc.Text = "Kitap Talebi Oluştur";
            btnTalepAc.UseVisualStyleBackColor = false;
            btnTalepAc.Click += btnTalepAc_Click_1;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(1024, 54);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(46, 47);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // KullaniciForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1311, 447);
            Controls.Add(pictureBox1);
            Controls.Add(btnTalepAc);
            Controls.Add(dgvUzerimdekiler);
            Name = "KullaniciForm";
            Text = "KullaniciForm";
            Load += KullaniciForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUzerimdekiler).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvUzerimdekiler;
        private Button btnTalepAc;
        private PictureBox pictureBox1;
    }
}