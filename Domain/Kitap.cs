using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneYonetimi4.Domain
{
    public class Kitap
    {
        public Kitap (int gISBN, string gKitapAdi, string gYazarAdi, string gYayinevi, string gTur, int gBasimYili, int gStokAdet)
        {
            this.ISBN = gISBN;
            this.KitapAdi = gKitapAdi;
            this.YazarAdi = gYazarAdi;
            this.Yayinevi = gYayinevi;
            this.Tur = gTur;
            this.BasimYili = gBasimYili;
            this.StokAdet = gStokAdet;
        }
        public Kitap ()
        {

        }

        int kitapID;
        public int KitapID
        {
            get { return kitapID; }
            set { kitapID = value; }
        }

        int isbn;
        public int ISBN
        {
            get { return isbn; }
            set { isbn = value; }
        }

        string kitapAdi;
        public string KitapAdi
        {
            get { return kitapAdi; }
            set { kitapAdi = value; }
        }

        string yazarAdi;
        public string YazarAdi
        {
            get { return yazarAdi; }
            set { yazarAdi = value; }
        }

        string yayinevi;
        public string Yayinevi
        {
            get { return yayinevi; }
            set { yayinevi = value; }
        }

        string tur;
        public string Tur
        {
            get { return tur; }
            set { tur = value; }
        }

        int basimYili;
        public int BasimYili
        {
            get { return basimYili; }
            set { basimYili = value; }
        }

        int stokAdet;
        public int StokAdet
        {
            get { return stokAdet; }
            set { stokAdet = value; }
        }
    }
}
