using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KutuphaneYonetimi4.Service;

namespace KutuphaneYonetimi4
{
    public partial class OduncForm : Form
    {
        public OduncForm()
        {
            InitializeComponent();
        }

        private void ListeyiYenile()
        {
            KutuphaneYonetimi4.DAL.OduncDAO odao = new KutuphaneYonetimi4.DAL.OduncDAO();
            dgvOduncListesi.DataSource = odao.TeslimEdilmeyenleriGetir();
        }

        private void OduncForm_Load(object sender, EventArgs e)
        {
            ListeyiYenile();
        }

        private void btnOduncVer_Click(object sender, EventArgs e)
        {
            OduncService os = new OduncService();
            // Mesajı değişkene alıyoruz
            string sonucMesaji = os.oduncIslemiYap(txtUyeMail.Text, int.Parse(txtKitapISBN.Text), DateTime.Now, dtpTeslimTarihi.Value);

            // Ekranda ne olduğunu mutlaka göster!
            MessageBox.Show(sonucMesaji);

            if (sonucMesaji == "İşlem Başarılı!")
            {
                ListeyiYenile();
            }
        }

        private void btnIadeAl_Click(object sender, EventArgs e)
        {
            if (dgvOduncListesi.CurrentRow != null)
            {
                // Grid'deki gizli ID'leri alıyoruz
                int islemID = Convert.ToInt32(dgvOduncListesi.CurrentRow.Cells["islemID"].Value);
                int kitapISBN = Convert.ToInt32(dgvOduncListesi.CurrentRow.Cells["ISBN"].Value);

                OduncService os = new OduncService();
                os.iadeIslemiYap(islemID, kitapISBN);

                MessageBox.Show("Kitap başarıyla iade alındı ve stok güncellendi!");
                ListeyiYenile(); // Listeyi güncelle ki iade edilen listeden düşsün
            }
        }
    }
}
