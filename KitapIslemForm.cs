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
    public partial class KitapIslemForm : Form
    {
        public KitapIslemForm()
        {
            InitializeComponent();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            KitapService ks = new KitapService();
            dgvKitaplar.DataSource = ks.kitapListesi();
        }

        private void dgvKitaplar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtSilISBN.Text = dgvKitaplar.CurrentRow.Cells["ISBN"].Value.ToString();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            KitapService ks = new KitapService();

            ks.kitapKaydet(Convert.ToInt32(txtISBN.Text),
                txtKitapAdi.Text,
                txtYazarAdi.Text,
                txtYayinevi.Text,
                cmbKitapTuru.SelectedItem.ToString(),
                Convert.ToInt32(txtBasimYili.Text),
                Convert.ToInt32(txtStokAdedi.Text)
            );

            MessageBox.Show("Kitap başarıyla eklendi!");
            btnListele.PerformClick();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            //Bütün bilgileri tekrar alıp sileceğime öznel değer olan ISBN alıyorum
            KitapService ks = new KitapService();
            ks.kitapSil(Convert.ToInt32(txtSilISBN.Text));

            MessageBox.Show("Kitap silindi!");
            btnListele.PerformClick();
        }
    }
}
