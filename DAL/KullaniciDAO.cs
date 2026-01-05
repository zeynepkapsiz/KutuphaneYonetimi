using KutuphaneYonetimi4.Domain;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public void UyeKaydet(Kullanici kUye)
        {
            try
            {
                baglanti.Open();
                string sorgu = "INSERT INTO kutuphaneKullanici (kullaniciAd, kullaniciSoyad, kullaniciTel, kullaniciMail, sifre, uyelikTarih, role) " +
                               "VALUES (@p1, @p2, @p3, @p4, @p5, @p6, @p7)";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", kUye.KullaniciAd);
                komut.Parameters.AddWithValue("@p2", kUye.KullaniciSoyad);
                komut.Parameters.AddWithValue("@p3", kUye.KullaniciTel);
                komut.Parameters.AddWithValue("@p4", kUye.KullaniciMail);
                komut.Parameters.AddWithValue("@p5", kUye.Sifre);
                komut.Parameters.AddWithValue("@p6", kUye.UyelikTarih);
                komut.Parameters.AddWithValue("@p7", kUye.Role);

                komut.ExecuteNonQuery();
            }
  
            finally
            {
                baglanti.Close();
            }
        }

        public int MailIleIDGetir(string mail)
        {
            int id = -1; // Bulunamazsa -1 dönecek
            try
            {
                baglanti.Open();
                string sorgu = "SELECT kullaniciID FROM kutuphaneKullanici WHERE kullaniciMail = @p1";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", mail);

                object sonuc = komut.ExecuteScalar();
                if (sonuc != null)
                {
                    id = Convert.ToInt32(sonuc);
                }
            }
            catch 
            { 
            }
            finally 
            { 
                baglanti.Close();
            }

            return id;
        }

        internal int GirisYap(string mail, string sifre)
        {
            int id = -1;
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                string sorgu = "SELECT kullaniciID FROM kutuphaneKullanici WHERE kullaniciMail=@p1 AND sifre=@p2";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", mail.Trim()); 
                komut.Parameters.AddWithValue("@p2", sifre.Trim());

                object sonuc = komut.ExecuteScalar();

                if (sonuc != null && sonuc != DBNull.Value)
                {
                    id = Convert.ToInt32(sonuc);
                }
            }
            catch (Exception ex)
            {
              
                System.Windows.Forms.MessageBox.Show("SQL Hatası: " + ex.Message);
                id = -1;
            }
            finally { baglanti.Close(); }

            return id;
        }

        public DataTable TumKullanicilariGetir()
        {
            DataTable dt = new DataTable();
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();
                string sorgu = "SELECT kullaniciID, kullaniciAd, kullaniciSoyad, kullaniciMail, role FROM kutuphaneKullanici";
                MySqlDataAdapter da = new MySqlDataAdapter(sorgu, baglanti);
                da.Fill(dt);
            }
            catch (Exception ex) { System.Windows.Forms.MessageBox.Show("Liste Hatası: " + ex.Message); }
            finally { baglanti.Close(); }
            return dt;
        }

        public bool KullaniciEkle(string ad, string soyad, string tel, string mail, string sifre, string rol)
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();
                string sorgu = "INSERT INTO kutuphaneKullanici (kullaniciAd, kullaniciSoyad, kullaniciTel, kullaniciMail, sifre, role, uyelikTarih) " +
                               "VALUES (@p1, @p2, @p3, @p4, @p5, @p6, CURDATE())";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", ad);
                komut.Parameters.AddWithValue("@p2", soyad);
                komut.Parameters.AddWithValue("@p3", tel);
                komut.Parameters.AddWithValue("@p4", mail);
                komut.Parameters.AddWithValue("@p5", sifre);
                komut.Parameters.AddWithValue("@p6", rol);

                return komut.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Ekleme Hatası: " + ex.Message);
                return false;
            }
            finally { baglanti.Close(); }

        }
        public bool KullaniciSil(int id)
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();
                string sorgu = "DELETE FROM kutuphaneKullanici WHERE kullaniciID = @p1";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", id);
                return komut.ExecuteNonQuery() > 0;
            }
            catch { return false; }
            finally { baglanti.Close(); }
        }
    }
}
