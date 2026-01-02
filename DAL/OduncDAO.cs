using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;
using KutuphaneYonetimi4.Domain;

namespace KutuphaneYonetimi4.DAL
{
    internal class OduncDAO
    {
        MySqlConnection baglanti = new MySqlConnection("Server=172.21.54.253;Database=26_132430055;User ID=26_132430055;Password=İnif123.;");

        // 1. ÖDÜNÇ VERME (Kayıt Ekleme)
        public void OduncVer(OduncIslem islem)
        {
            try
            {
                baglanti.Open();
               
                string sorgu = "INSERT INTO oduncIslem (kullaniciID, kitapID, verilisTarihi, teslimTarihi, iadeDurumu) " +
                               "VALUES (@p1, @p2, @p3, @p4, @p5)";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", islem.kullaniciID);
                komut.Parameters.AddWithValue("@p2", islem.kitapID);
                komut.Parameters.AddWithValue("@p3", islem.verilisTarihi);
                komut.Parameters.AddWithValue("@p4", islem.teslimTarihi);
                komut.Parameters.AddWithValue("@p5", 0); 
                komut.ExecuteNonQuery();
            }
            finally { baglanti.Close(); }
        }

        
        public void IadeAl(int islemID, int kitapISBN)
        {
            try
            {
                baglanti.Open();
                
                string sorgu = "UPDATE oduncIslem SET iadeDurumu = 1 WHERE islemID = @p1";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", islemID);
                komut.ExecuteNonQuery();

                MySqlCommand stokKomut = new MySqlCommand("UPDATE kitapListe SET stokAdet = stokAdet + 1 WHERE ISBN=@p1", baglanti);
                stokKomut.Parameters.AddWithValue("@p1", kitapISBN);
                stokKomut.ExecuteNonQuery();
            }
            finally { baglanti.Close(); }
        }

      
        public DataTable TeslimEdilmeyenleriGetir()
        {
            DataTable tablo = new DataTable();
            try
            {
                baglanti.Open();
               
                string sorgu = "SELECT O.islemID, K.kullaniciMail, L.kitapAdi, L.ISBN, O.teslimTarihi " +
                               "FROM oduncIslem O " +
                               "JOIN kutuphaneKullanici K ON O.kullaniciID = K.kullaniciID " +
                               "JOIN kitapListe L ON O.kitapID = L.ISBN " +
                               "WHERE O.iadeDurumu = 0";

                MySqlDataAdapter da = new MySqlDataAdapter(sorgu, baglanti);
                da.Fill(tablo);
            }
            finally { baglanti.Close(); }
            return tablo;
        }
    }
}
