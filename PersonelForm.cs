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
    public partial class PersonelForm : Form
    {
        public PersonelForm()
        {
            InitializeComponent();
        }

        private void btnKitapIslemleri_Click(object sender, EventArgs e)
        {
            KitapIslemForm kitapForm = new KitapIslemForm();
            kitapForm.Show();
        }

        private void btnUyeIslemleri_Click(object sender, EventArgs e)
        {
            UyeIslemForm uyeForm = new UyeIslemForm();
            uyeForm.Show();
        }

        private void btnOduncIslemleri_Click(object sender, EventArgs e)
        {
            OduncForm odunc = new OduncForm();
            odunc.Show();
        }
    }
}
