namespace KutuphaneYonetimi4
{
    partial class OduncForm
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
            txtUyeMail = new TextBox();
            txtKitapISBN = new TextBox();
            dtpTeslimTarihi = new DateTimePicker();
            btnOduncVer = new Button();
            dgvOduncListesi = new DataGridView();
            btnIadeAl = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOduncListesi).BeginInit();
            SuspendLayout();
            // 
            // txtUyeMail
            // 
            txtUyeMail.Location = new Point(141, 83);
            txtUyeMail.Name = "txtUyeMail";
            txtUyeMail.Size = new Size(227, 27);
            txtUyeMail.TabIndex = 0;
            // 
            // txtKitapISBN
            // 
            txtKitapISBN.Location = new Point(141, 138);
            txtKitapISBN.Name = "txtKitapISBN";
            txtKitapISBN.Size = new Size(227, 27);
            txtKitapISBN.TabIndex = 1;
            // 
            // dtpTeslimTarihi
            // 
            dtpTeslimTarihi.Location = new Point(141, 191);
            dtpTeslimTarihi.Name = "dtpTeslimTarihi";
            dtpTeslimTarihi.Size = new Size(227, 27);
            dtpTeslimTarihi.TabIndex = 2;
            // 
            // btnOduncVer
            // 
            btnOduncVer.Location = new Point(207, 254);
            btnOduncVer.Name = "btnOduncVer";
            btnOduncVer.Size = new Size(94, 29);
            btnOduncVer.TabIndex = 3;
            btnOduncVer.Text = "button1";
            btnOduncVer.UseVisualStyleBackColor = true;
            btnOduncVer.Click += btnOduncVer_Click;
            // 
            // dgvOduncListesi
            // 
            dgvOduncListesi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOduncListesi.Location = new Point(569, 83);
            dgvOduncListesi.Name = "dgvOduncListesi";
            dgvOduncListesi.RowHeadersWidth = 51;
            dgvOduncListesi.Size = new Size(712, 188);
            dgvOduncListesi.TabIndex = 4;
            // 
            // btnIadeAl
            // 
            btnIadeAl.Location = new Point(865, 322);
            btnIadeAl.Name = "btnIadeAl";
            btnIadeAl.Size = new Size(94, 29);
            btnIadeAl.TabIndex = 5;
            btnIadeAl.Text = "button2";
            btnIadeAl.UseVisualStyleBackColor = true;
            btnIadeAl.Click += btnIadeAl_Click;
            // 
            // OduncForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1370, 557);
            Controls.Add(btnIadeAl);
            Controls.Add(dgvOduncListesi);
            Controls.Add(btnOduncVer);
            Controls.Add(dtpTeslimTarihi);
            Controls.Add(txtKitapISBN);
            Controls.Add(txtUyeMail);
            Name = "OduncForm";
            Text = "OduncForm";
            Load += OduncForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOduncListesi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUyeMail;
        private TextBox txtKitapISBN;
        private DateTimePicker dtpTeslimTarihi;
        private Button btnOduncVer;
        private DataGridView dgvOduncListesi;
        private Button btnIadeAl;
    }
}