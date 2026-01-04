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
        public string stokSorgu = "UPDATE kitapListe SET stokAdet = stokAdet - 1 WHERE ISBN = @isbn";
        // 1. ÖDÜNÇ VERME (Kayıt Ekleme)
        public void OduncVer(OduncIslem islem)
        {
            try
            {
                baglanti.Open();

                string ekleSorgu = "INSERT INTO OduncIslem (kullaniciID, kitapID, verilisTarihi, teslimTarihi, iadeDurumu) " +
                                   "VALUES (@p1, @p2, @p3, @p4, 0)";
                MySqlCommand ekleKomut = new MySqlCommand(ekleSorgu, baglanti);
                ekleKomut.Parameters.AddWithValue("@p1", islem.kullaniciID);
                ekleKomut.Parameters.AddWithValue("@p2", islem.kitapID); // Burası veritabanındaki kitapID (ISBN)
                ekleKomut.Parameters.AddWithValue("@p3", islem.verilisTarihi);
                ekleKomut.Parameters.AddWithValue("@p4", islem.teslimTarihi);
                ekleKomut.ExecuteNonQuery();

                string stokSorgu = "UPDATE kitapListe SET stokAdet = stokAdet - 1 WHERE ISBN = @isbn";
                MySqlCommand stokKomut = new MySqlCommand(stokSorgu, baglanti);
                stokKomut.Parameters.AddWithValue("@isbn", islem.kitapID);

                int etkilenenSatir = stokKomut.ExecuteNonQuery();

                // Eğer etkilenenSatir 0 ise, yazdığın ISBN veritabanında bulunamamış demektir!
                if (etkilenenSatir == 0)
                {
                    MessageBox.Show("Hata: ISBN yanlış olabilir.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı Hatası: " + ex.Message);
            }
            finally { baglanti.Close(); }
        }


        public void IadeAl(int islemID, int kitapISBN)
        {
            try
            {
                baglanti.Open();
                
                string sorgu = "UPDATE OduncIslem SET iadeDurumu = 1 WHERE islemID = @p1";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", islemID);
                komut.ExecuteNonQuery();

                MySqlCommand stokKomut = new MySqlCommand("UPDATE kitapListe SET stokAdet = stokAdet + 1 WHERE ISBN=@p1", baglanti);
                stokKomut.Parameters.AddWithValue("@p1", kitapISBN);
                stokKomut.ExecuteNonQuery();
            }
            finally { baglanti.Close(); }
        }

        public int AktifOduncSayisiGetir(int uID)
        {
            int sayi = 0;
            try
            {
                baglanti.Open();
                string sorgu = "SELECT COUNT(*) FROM oduncIslem WHERE kullaniciID = @p1 AND iadeDurumu = 0";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", uID);

                // ExecuteScalar tek bir değer (sayı) döndürmek için kullanılır
                sayi = Convert.ToInt32(komut.ExecuteScalar());
            }
            catch { sayi = 0; } // Hata olursa 0 döndür ki işlem güvenli kalsın
            finally { baglanti.Close(); }

            return sayi; // CS0161 hatasını bu satır çözer
        }

        public DataTable TeslimEdilmeyenleriGetir()
        {
            DataTable tablo = new DataTable();
            try
            {
                baglanti.Open();
               
                string sorgu = "SELECT O.islemID, K.kullaniciMail, L.kitapAdi, L.ISBN, O.teslimTarihi " +
                               "FROM OduncIslem O " +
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
