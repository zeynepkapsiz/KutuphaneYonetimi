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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            dgvGecikenler = new DataGridView();
            dgvTurler = new DataGridView();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGecikenler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTurler).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(1, 2);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(798, 445);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dgvGecikenler);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(790, 412);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Geciken Kitaplar";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgvTurler);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(790, 412);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Tür İstatistikleri";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvGecikenler
            // 
            dgvGecikenler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGecikenler.Location = new Point(30, 29);
            dgvGecikenler.Name = "dgvGecikenler";
            dgvGecikenler.RowHeadersWidth = 51;
            dgvGecikenler.Size = new Size(726, 352);
            dgvGecikenler.TabIndex = 0;
            // 
            // dgvTurler
            // 
            dgvTurler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTurler.Location = new Point(25, 33);
            dgvTurler.Name = "dgvTurler";
            dgvTurler.RowHeadersWidth = 51;
            dgvTurler.Size = new Size(726, 345);
            dgvTurler.TabIndex = 0;
            // 
            // YoneticiForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Name = "YoneticiForm";
            Text = "YoneticiForm";
            Load += YoneticiForm_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvGecikenler).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTurler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private DataGridView dgvGecikenler;
        private DataGridView dgvTurler;
    }
}