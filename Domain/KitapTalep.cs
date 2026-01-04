using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneYonetimi4.Domain
{
    public class KitapTalep
    {
        public int kullaniciID { get; set; }
        public string kitapAdi { get; set; }
        public string yazarAdi { get; set; }
        public DateTime talepTarihi { get; set; }

        public KitapTalep(int kID, string kAd, string yAd, DateTime tarih)
        {
            this.kullaniciID = kID;
            this.kitapAdi = kAd;
            this.yazarAdi = yAd;
            this.talepTarihi = tarih;
        }
    }
}
