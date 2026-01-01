using KutuphaneYonetimi4.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KutuphaneYonetimi4
{
    public partial class UyeIslemForm : Form
    {
        public UyeIslemForm()
        {
            InitializeComponent();
        }

        private void btnUyeKaydet_Click(object sender, EventArgs e)
        {
            KullaniciService ks = new KullaniciService();

            // Yeni üye kaydı (Rolü otomatik 'Kullanıcı' olarak gönderiyoruz)
            ks.uyeKayit
            (
                txtAd.Text,
                txtSoyad.Text,
                txtTel.Text,
                txtMail.Text,
                txtSifre.Text,
                dtpUyelikTarihi.Value,
                "Kullanıcı"
            );

            MessageBox.Show("Yeni üye başarıyla kaydedildi!");
        }
    }
}
