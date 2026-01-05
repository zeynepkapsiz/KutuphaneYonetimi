using KutuphaneYonetimi4.DAL;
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
    public partial class YoneticiForm : Form
    {
        public YoneticiForm()
        {
            InitializeComponent();
        }

        private void YoneticiForm_Load(object sender, EventArgs e)
        {
            KutuphaneYonetimi4.DAL.IstatistikDAO idao = new KutuphaneYonetimi4.DAL.IstatistikDAO();
            dgvGecikenler.DataSource = idao.GecikenKitaplariGetir();
            dgvTurler.DataSource = idao.KitapTurDagilimiGetir();
            dgvTalepler.DataSource = idao.KitapTalepleriniGetir();
            dgvAylikRapor.DataSource = idao.AylikOduncIstatistikGetir();
        }

        private void tabPage5_Click(object sender, EventArgs e)
        {

        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {

            KutuphaneYonetimi4.DAL.KullaniciDAO kdao = new KutuphaneYonetimi4.DAL.KullaniciDAO();

            // Tüm alanları veri tabanı yapına göre gönderiyoruz
            bool sonuc = kdao.KullaniciEkle(txtAd.Text, txtSoyad.Text, txtTel.Text, txtMail.Text, txtSifre.Text, cmbRol.SelectedItem.ToString());

            if (sonuc)
            {
                MessageBox.Show("Kayıt Başarılı!");
                dgvKullanicilar.DataSource = kdao.TumKullanicilariGetir(); // Listeyi yenile
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.SelectedRows.Count > 0)
            {
                int seciliID = Convert.ToInt32(dgvKullanicilar.SelectedRows[0].Cells["kullaniciID"].Value);

                DialogResult onay = MessageBox.Show("Bu kullanıcıyı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (onay == DialogResult.Yes)
                {
                    KutuphaneYonetimi4.DAL.KullaniciDAO kdao = new KutuphaneYonetimi4.DAL.KullaniciDAO();
                    if (kdao.KullaniciSil(seciliID))
                    {
                        MessageBox.Show("Kullanıcı başarıyla silindi.");
                        dgvKullanicilar.DataSource = kdao.TumKullanicilariGetir();
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek istediğiniz kullanıcıyı tablodan seçin!");
            }
        }
    }
}
