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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvOduncListesi).BeginInit();
            SuspendLayout();
            // 
            // txtUyeMail
            // 
            txtUyeMail.Location = new Point(216, 104);
            txtUyeMail.Name = "txtUyeMail";
            txtUyeMail.Size = new Size(227, 27);
            txtUyeMail.TabIndex = 0;
            // 
            // txtKitapISBN
            // 
            txtKitapISBN.Location = new Point(216, 159);
            txtKitapISBN.Name = "txtKitapISBN";
            txtKitapISBN.Size = new Size(227, 27);
            txtKitapISBN.TabIndex = 1;
            // 
            // dtpTeslimTarihi
            // 
            dtpTeslimTarihi.Location = new Point(216, 212);
            dtpTeslimTarihi.Name = "dtpTeslimTarihi";
            dtpTeslimTarihi.Size = new Size(227, 27);
            dtpTeslimTarihi.TabIndex = 2;
            // 
            // btnOduncVer
            // 
            btnOduncVer.BackColor = Color.Teal;
            btnOduncVer.ForeColor = Color.Azure;
            btnOduncVer.Location = new Point(282, 275);
            btnOduncVer.Name = "btnOduncVer";
            btnOduncVer.Size = new Size(94, 29);
            btnOduncVer.TabIndex = 3;
            btnOduncVer.Text = "Ödünç Ver";
            btnOduncVer.UseVisualStyleBackColor = false;
            btnOduncVer.Click += btnOduncVer_Click;
            // 
            // dgvOduncListesi
            // 
            dgvOduncListesi.BackgroundColor = SystemColors.GradientActiveCaption;
            dgvOduncListesi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOduncListesi.Location = new Point(569, 83);
            dgvOduncListesi.Name = "dgvOduncListesi";
            dgvOduncListesi.RowHeadersWidth = 51;
            dgvOduncListesi.Size = new Size(712, 188);
            dgvOduncListesi.TabIndex = 4;
            // 
            // btnIadeAl
            // 
            btnIadeAl.BackColor = Color.Teal;
            btnIadeAl.ForeColor = Color.Azure;
            btnIadeAl.Location = new Point(865, 322);
            btnIadeAl.Name = "btnIadeAl";
            btnIadeAl.Size = new Size(94, 29);
            btnIadeAl.TabIndex = 5;
            btnIadeAl.Text = "İade Al";
            btnIadeAl.UseVisualStyleBackColor = false;
            btnIadeAl.Click += btnIadeAl_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Teal;
            label1.Location = new Point(127, 107);
            label1.Name = "label1";
            label1.Size = new Size(60, 20);
            label1.TabIndex = 6;
            label1.Text = "E-posta";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Teal;
            label2.Location = new Point(107, 162);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 7;
            label2.Text = "Kitap ISBN";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Teal;
            label3.Location = new Point(68, 217);
            label3.Name = "label3";
            label3.Size = new Size(119, 20);
            label3.TabIndex = 8;
            label3.Text = "Son Teslim Tarihi";
            // 
            // OduncForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            ClientSize = new Size(1370, 557);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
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
        private Label label1;
        private Label label2;
        private Label label3;
    }
}