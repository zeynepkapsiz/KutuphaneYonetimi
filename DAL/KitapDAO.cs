using KutuphaneYonetimi4.Domain;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace KutuphaneYonetimi4.DAL
{
    internal class KitapDAO
    {
        MySqlConnection baglanti = new MySqlConnection("Server=172.21.54.253;Database=26_132430055;User ID=26_132430055;Password=İnif123.;");

        public void KitapKaydet(Kitap gKitap)
        {
            try
            {
                baglanti.Open();
                string sorgu = "insert into kitapListe (ISBN, kitapAdi, yazarAdi, yayinevi, tur, basimYili, stokAdet) " +
                               "values (@p1, @p2, @p3, @p4, @p5, @p6, @p7)";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@p1", gKitap.ISBN);
                komut.Parameters.AddWithValue("@p2", gKitap.KitapAdi);
                komut.Parameters.AddWithValue("@p3", gKitap.YazarAdi);
                komut.Parameters.AddWithValue("@p4", gKitap.Yayinevi);
                komut.Parameters.AddWithValue("@p5", gKitap.Tur);
                komut.Parameters.AddWithValue("@p6", gKitap.BasimYili);
                komut.Parameters.AddWithValue("@p7", gKitap.StokAdet);

                komut.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hata oluştu: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }
        public void KitapSil(int gISBN)
        {
            try
            {
                baglanti.Open();

                // ISBN tekrarı olmayan özel bir numara olduğu için onu seçtim
                string sorgu = "delete from kitapListe where ISBN = @p1";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@p1", gISBN);

                komut.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Silme hatası: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

        public int StokGetir(int isbn)
        {
            int stok = 0;
            try
            {
                baglanti.Open();
                string sorgu = "SELECT stokAdet FROM kitapListe WHERE ISBN = @p1";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", isbn);

                object sonuc = komut.ExecuteScalar();
                if (sonuc != null) stok = Convert.ToInt32(sonuc);
            }
            catch { stok = 0; }
            finally { baglanti.Close(); }

            return stok;
        }
        public DataTable KitaplariGetir()
        {
            DataTable tablo = new DataTable();
            try
            {
                baglanti.Open();
                string sorgu = "SELECT * FROM kitapListe";
                MySqlDataAdapter da = new MySqlDataAdapter(sorgu, baglanti);
                da.Fill(tablo);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Listeleme Hatası: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
            return tablo;

 

        }
    }
}
