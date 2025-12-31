using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using KutuphaneYonetimi4.Domain;

namespace KutuphaneYonetimi4.DAL
{
    internal class KullaniciDAO
    {
        MySqlConnection baglanti = new MySqlConnection("Server=172.21.54.253;Database=26_132430055;User ID=26_132430055;Password=İnif123.;");

        public string GirisKontrol(string kMail, string kSifre)
        {
            string bulunanRol = "";
            try
            {
                baglanti.Open();
                string sorgu = "SELECT role FROM kutuphaneKullanici WHERE kullaniciMail=@p1 AND sifre=@p2";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", kMail);
                komut.Parameters.AddWithValue("@p2", kSifre);

                object? sonuc = komut.ExecuteScalar();

                if (sonuc != null && sonuc != DBNull.Value)
                {
                    bulunanRol = sonuc.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hata: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
            return bulunanRol;
        }
    }
}
