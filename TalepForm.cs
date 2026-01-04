using KutuphaneYonetimi4.DAL;
using KutuphaneYonetimi4.Domain;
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
    public partial class TalepForm : Form
    {
        int _uyeID;
        public TalepForm(int uyeID) { InitializeComponent(); _uyeID = uyeID; }

        private void btnGonder_Click(object sender, EventArgs e)
        {
            TalepDAO dao = new TalepDAO();
            dao.TalepEkle(new KitapTalep(_uyeID, txtKitap.Text, txtYazar.Text, DateTime.Now));
            MessageBox.Show("Talebiniz iletildi!");
            this.Close();
        }
    }
}
