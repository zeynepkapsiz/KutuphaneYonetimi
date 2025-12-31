using KutuphaneYonetimi4.DAL;
using KutuphaneYonetimi4.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneYonetimi4.Service
{
    internal class KitapService
    {
        public void kitapKaydet(int kISBN, string kKitapAdi, string kYazarAdi, string kYayinevi, string kTur, int kBasimYili, int kStokAdet)
        {
            (new KitapDAO()).KitapKaydet(new Kitap(kISBN, kKitapAdi, kYazarAdi, kYayinevi, kTur, kBasimYili, kStokAdet));
        }
        public void kitapSil(int kISBN)
        {
            (new KitapDAO()).KitapSil(kISBN);
        }
        public DataTable kitapListesi()
        {
            return (new KitapDAO()).KitaplariGetir();
        }
    }
}
