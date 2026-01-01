using KutuphaneYonetimi4.DAL;
using KutuphaneYonetimi4.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneYonetimi4.Service
{
    public class KullaniciService
    {
        public string kullaniciGirisYap(string kMail, string kSifre)
        {
            KullaniciDAO kdao = new KullaniciDAO();
            return kdao.GirisKontrol(kMail, kSifre);
        }
        public void uyeKayit(string kAd, string kSoyad, string kTel, string kMail, string kSifre, DateTime kTarih, string kRole)
        {
            (new KullaniciDAO()).UyeKaydet(new Kullanici(kAd, kSoyad, kTel, kMail, kSifre, kTarih, kRole));
        }
    }
}
