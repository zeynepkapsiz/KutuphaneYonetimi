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

            // 2. STOK KONTROLÜ (Kritik nokta burası!)
            int mevcutStok = (new KitapDAO()).StokGetir(kISBN);
            if (mevcutStok <= 0) // Stok 0 veya daha azsa...
            {
                return "Hata: Stokta kitap yok! Veremezsin."; // BURADA METOT BİTER, ALTTAKİ KOD ÇALIŞMAZ
            }

            // 3. ÜYE LİMİT KONTROLÜ
            int aktifKitap = (new OduncDAO()).AktifOduncSayisiGetir(uID);
            if (aktifKitap >= 2) //
            {
                return "Hata: Bu üye zaten 2 kitap almış. Limit doldu!"; // BURADA METOT BİTER
            }

            (new OduncDAO()).OduncVer(new OduncIslem(uID, kISBN, vTarih, tTarih, 0));
            return "İşlem Başarılı!";
        }

        public void iadeIslemiYap(int islemID, int kISBN)
        {
            (new OduncDAO()).IadeAl(islemID, kISBN);
        }
    }
}
