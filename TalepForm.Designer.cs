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
            txtKitap = new TextBox();
            txtYazar = new TextBox();
            btnGonder = new Button();
            SuspendLayout();
            // 
            // txtKitap
            // 
            txtKitap.Location = new Point(118, 98);
            txtKitap.Name = "txtKitap";
            txtKitap.Size = new Size(222, 27);
            txtKitap.TabIndex = 0;
            // 
            // txtYazar
            // 
            txtYazar.Location = new Point(118, 159);
            txtYazar.Name = "txtYazar";
            txtYazar.Size = new Size(222, 27);
            txtYazar.TabIndex = 1;
            // 
            // btnGonder
            // 
            btnGonder.Location = new Point(160, 226);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(132, 29);
            btnGonder.TabIndex = 2;
            btnGonder.Text = "Talep Oluştur";
            btnGonder.UseVisualStyleBackColor = true;
            btnGonder.Click += btnGonder_Click;
            // 
            // TalepForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(465, 383);
            Controls.Add(btnGonder);
            Controls.Add(txtYazar);
            Controls.Add(txtKitap);
            Name = "TalepForm";
            Text = "TalepForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtKitap;
        private TextBox txtYazar;
        private Button btnGonder;
    }
}