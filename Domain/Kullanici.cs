using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneYonetimi4.Domain
{
    public class Kullanici
    {
        public Kullanici(string kAd, string kSoyad, string kTel, string kMail, string kSifre, DateTime kTarih, string kRole)
        {
            this.KullaniciAd = kAd;
            this.KullaniciSoyad = kSoyad;
            this.KullaniciTel = kTel;
            this.KullaniciMail = kMail;
            this.Sifre = kSifre;
            this.UyelikTarih = kTarih;
            this.Role = kRole;
        }

        public Kullanici()
        {
        }


        int kullaniciID;
        public int KullaniciID
        {
            get { return kullaniciID; }
            set { kullaniciID = value; }
        }

        string kullaniciAd = "";
        public string KullaniciAd
        {
            get { return kullaniciAd; }
            set { kullaniciAd = value; }
        }

        string kullaniciSoyad = "";
        public string KullaniciSoyad
        {
            get { return kullaniciSoyad; }
            set { kullaniciSoyad = value; }
        }

        string kullaniciTel = "";
        public string KullaniciTel
        {
            get { return kullaniciTel; }
            set { kullaniciTel = value; }
        }

        string kullaniciMail = "";
        public string KullaniciMail
        {
            get { return kullaniciMail; }
            set { kullaniciMail = value; }
        }

        string sifre = "";
        public string Sifre
        {
            get { return sifre; }
            set { sifre = value; }
        }

        DateTime uyelikTarih;
        public DateTime UyelikTarih
        {
            get { return uyelikTarih; }
            set { uyelikTarih = value; }
        }

        string role = "";
        public string Role
        {
            get { return role; }
            set { role = value; }
        }
    }
}
}
