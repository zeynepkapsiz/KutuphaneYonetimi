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
        }
    }
}
