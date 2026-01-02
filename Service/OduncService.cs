using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KutuphaneYonetimi4.DAL;
using KutuphaneYonetimi4.Domain;

namespace KutuphaneYonetimi4.Service
{
    internal class OduncService
    {
        public string oduncIslemiYap(string kMail, int kISBN, DateTime vTarih, DateTime tTarih)
        {
          
            int uID = (new KullaniciDAO()).MailIleIDGetir(kMail);
            if (uID == -1) return "Hata: Üye bulunamadı!";

            OduncDAO odao = new OduncDAO();
            odao.OduncVer(new OduncIslem(uID, kISBN, vTarih, tTarih, 0));

            return "İşlem Başarılı!";
        }

        public void iadeIslemiYap(int islemID, int kISBN)
        {
            (new OduncDAO()).IadeAl(islemID, kISBN);
        }
    }
}
