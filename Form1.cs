using KutuphaneYonetimi4.DAL;

namespace KutuphaneYonetimi4
{
    public partial class Form1 : Form
    {
        string[] kitapSozleri = {
      "Kitaplar, sessiz öðretmenlerdir.",
      "Okumak, iki ruh arasýnda kurulan bir köprüdür.",
      "Bir kütüphane, bir hapishaneyi kapatýr.",
      "Kitap, cebinizde taþýdýðýnýz bir bahçe gibidir.",
      "Ýyi bir kitap, iyi bir arkadaþtýr.",
      "Kitapsýz bir ev, ruhsuz bir beden gibidir.",
      "Okumak gýdadýr, okuyan insan tok kalýr.",
      "Bir kitap dünyadan daha büyüktür.",
      "Kitaplar ruhun ilacýdýr." };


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

                this.Hide(); // Ekranýný gizleme
            }
            else
            {
                MessageBox.Show("Hata: Mail veya Þifre yanlýþ! Lütfen tekrar deneyin.");
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Random rnd = new Random();
            int index = rnd.Next(kitapSozleri.Length);
            lblKitapSozu.Text = "“ " + kitapSozleri[index] + " ”";
        }

        private void lblKitapSozu_Click(object sender, EventArgs e)
        {


        }
    }
}
