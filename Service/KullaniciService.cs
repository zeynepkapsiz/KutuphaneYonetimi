using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KutuphaneYonetimi4.DAL;

namespace KutuphaneYonetimi4.Service
{
    public class KullaniciService
    {
        public string kullaniciGirisYap(string kMail, string kSifre)
        {
            KullaniciDAO kdao = new KullaniciDAO();
            return kdao.GirisKontrol(kMail, kSifre);
        }
    }
}
