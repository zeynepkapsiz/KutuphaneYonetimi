using KutuphaneYonetimi4.DAL;

namespace KutuphaneYonetimi4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            int girisYapanID = (new KullaniciDAO()).GirisYap(txtMail.Text, txtSifre.Text);

            if (girisYapanID != -1) 
            {
                KutuphaneYonetimi4.Service.KullaniciService ks = new KutuphaneYonetimi4.Service.KullaniciService();
                string gelenRol = ks.kullaniciGirisYap(txtMail.Text, txtSifre.Text);

                if (gelenRol == "Yönetici")
                {
                    (new YoneticiForm()).Show();
                }
                else if (gelenRol == "Personel")
                {
                    (new PersonelForm()).Show();
                }
                else if (gelenRol == "Kullanýcý")
                {
                    MessageBox.Show("Kütüphanemize hoþ geldiniz!");
                    KullaniciForm kf = new KullaniciForm(girisYapanID);
                    kf.Show();
                }

                this.Hide(); // Ekranýný gizle
            }
            else
            {
                MessageBox.Show("Hata: Mail veya Þifre yanlýþ! Lütfen tekrar deneyin.");
            }

        }
    }
}
