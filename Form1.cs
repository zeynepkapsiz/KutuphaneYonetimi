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
            KutuphaneYonetimi4.Service.KullaniciService ks = new KutuphaneYonetimi4.Service.KullaniciService();

            string gelenRol = ks.kullaniciGirisYap(txtMail.Text, txtSifre.Text);

            if (gelenRol == "Yönetici")
            {
                YoneticiForm frm = new YoneticiForm();
                frm.Show();
                this.Hide(); // Giriþ ekranýný gizle
            }
            else if (gelenRol == "Personel")
            {
                PersonelForm frm = new PersonelForm();
                frm.Show();
                this.Hide();
            }
            else if (gelenRol == "Kullanýcý")
            {
                MessageBox.Show("Kütüphanemize hoþ geldiniz!");
                KullaniciForm frm = new KullaniciForm();
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hata: Mail veya Þifre yanlýþ! Lütfen tekrar deneyin.");
            }
        }
    }
}
