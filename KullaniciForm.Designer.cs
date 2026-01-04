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
            dgvUzerimdekiler = new DataGridView();
            btnTalepAc = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUzerimdekiler).BeginInit();
            SuspendLayout();
            // 
            // dgvUzerimdekiler
            // 
            dgvUzerimdekiler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUzerimdekiler.Location = new Point(95, 54);
            dgvUzerimdekiler.Name = "dgvUzerimdekiler";
            dgvUzerimdekiler.RowHeadersWidth = 51;
            dgvUzerimdekiler.Size = new Size(874, 282);
            dgvUzerimdekiler.TabIndex = 0;
            // 
            // btnTalepAc
            // 
            btnTalepAc.Location = new Point(1086, 54);
            btnTalepAc.Name = "btnTalepAc";
            btnTalepAc.Size = new Size(170, 29);
            btnTalepAc.TabIndex = 2;
            btnTalepAc.Text = "Kitap Talebi Oluştur";
            btnTalepAc.UseVisualStyleBackColor = true;
            btnTalepAc.Click += btnTalepAc_Click_1;
            // 
            // KullaniciForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1311, 447);
            Controls.Add(btnTalepAc);
            Controls.Add(dgvUzerimdekiler);
            Name = "KullaniciForm";
            Text = "KullaniciForm";
            Load += KullaniciForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUzerimdekiler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvUzerimdekiler;
        private Button btnTalepAc;
    }
}