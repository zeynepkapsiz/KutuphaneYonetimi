using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneYonetimi4.Domain
{
    internal class OduncIslem
    {
        public int islemID { get; set; } 
        public int kullaniciID { get; set; } 
        public int kitapID { get; set; } 
        public DateTime verilisTarihi { get; set; } 
        public DateTime teslimTarihi { get; set; }
        public int iadeDurumu { get; set; } 

        public OduncIslem(int kID, int kitID, DateTime vTarih, DateTime tTarih, int iade)
        {
            this.kullaniciID = kID;
            this.kitapID = kitID;
            this.verilisTarihi = vTarih;
            this.teslimTarihi = tTarih;
            this.iadeDurumu = iade;
        }
        public OduncIslem() 
        {
        }
    }
}
