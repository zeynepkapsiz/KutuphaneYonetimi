using MySql.Data.MySqlClient;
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
    public partial class KullaniciForm : Form
    {
        int kullaniciID;

        public KullaniciForm(int uyeID)
        {
            InitializeComponent();
            this.kullaniciID = uyeID;
        }



        private void KullaniciForm_Load(object sender, EventArgs e)
        {
            UzerimdekiKitaplariGetir();
        }

        private void UzerimdekiKitaplariGetir()
        {
            // Veritabanı bağlantısı
            MySqlConnection baglanti = new MySqlConnection("Server=172.21.54.253;Database=26_132430055;User ID=26_132430055;Password=İnif123.;");

            try
            {
                baglanti.Open();
                string sorgu = "SELECT L.kitapAdi, O.verilisTarihi, O.teslimTarihi " +
                               "FROM OduncIslem O " +
                               "JOIN kitapListe L ON O.kitapID = L.ISBN " +
                               "WHERE O.kullaniciID = @p1 AND O.iadeDurumu = 0";

                MySqlDataAdapter da = new MySqlDataAdapter(sorgu, baglanti);
                da.SelectCommand.Parameters.AddWithValue("@p1", this.kullaniciID);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvUzerimdekiler.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liste hatası: " + ex.Message);
            }
            finally { baglanti.Close(); }
        }


        private void btnTalepAc_Click_1(object sender, EventArgs e)
        {
            TalepForm tf = new TalepForm(kullaniciID);
            tf.Show();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
