using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data;

namespace KutuphaneYonetimi4.DAL
{
    internal class IstatistikDAO
    {
        MySqlConnection baglanti = new MySqlConnection("Server=172.21.54.253;Database=26_132430055;User ID=26_132430055;Password=İnif123.;");

        public DataTable GecikenKitaplariGetir()
        {
            DataTable dt = new DataTable();
            try
            {
                baglanti.Open();
                string sorgu = "SELECT K.kullaniciAd as 'Üye', L.kitapAdi as 'Kitap', O.teslimTarihi as 'Son Tarih' " +
                               "FROM OduncIslem O " +
                               "JOIN kutuphaneKullanici K ON O.kullaniciID = K.kullaniciID " +
                               "JOIN kitapListe L ON O.kitapID = L.ISBN " +
                               "WHERE O.iadeDurumu = 0 AND O.teslimTarihi < CURDATE()";

                MySqlDataAdapter da = new MySqlDataAdapter(sorgu, baglanti);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
            return dt;
        }
        public DataTable KitapTurDagilimiGetir()
        {
            DataTable dt = new DataTable();
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();
                string sorgu = "SELECT Tur as 'Kitap Türü', COUNT(*) as 'Kitap Sayısı' " +
                               "FROM kitapListe " +
                               "GROUP BY Tur " +
                               "ORDER BY COUNT(*) DESC";

                MySqlDataAdapter da = new MySqlDataAdapter(sorgu, baglanti);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Tür İstatistik Hatası: " + ex.Message);
            }
            finally { baglanti.Close(); }
            return dt;
        }
        public DataTable AylikOduncIstatistikGetir()
        {
            DataTable dt = new DataTable();
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                // HATA ÇÖZÜMÜ: Tablo adını 'OduncIslem' yaptık ve GROUP BY hatasını düzelttik
                // verilisTarihi sütununun adından emin ol, gerekirse 'oduncTarihi' yap.
                string sorgu = @"SELECT DATE_FORMAT(verilisTarihi, '%Y-%m') as 'Ay', 
                               COUNT(*) as 'Verilen Kitap Sayısı' 
                        FROM OduncIslem 
                        GROUP BY DATE_FORMAT(verilisTarihi, '%Y-%m') 
                        ORDER BY Ay DESC";

                MySqlDataAdapter da = new MySqlDataAdapter(sorgu, baglanti);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Aylık İstatistik Hatası: " + ex.Message);
            }
            finally { baglanti.Close(); }
            return dt;
        }
        public DataTable KitapTalepleriniGetir()
        {
            DataTable dt = new DataTable();
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();
                string sorgu = "SELECT kullaniciID as 'Üye ID', kitapAdi as 'İstenen Kitap', " +
                               "yazarAdi as 'Yazar', talepTarihi as 'Talep Tarihi' " +
                               "FROM kitapTalepleri ORDER BY talepTarihi DESC";

                MySqlDataAdapter da = new MySqlDataAdapter(sorgu, baglanti);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Talep Listeleme Hatası: " + ex.Message);
            }
            finally { baglanti.Close(); }
            return dt;
        }
    }
}
