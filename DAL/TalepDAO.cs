using KutuphaneYonetimi4.Domain;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneYonetimi4.DAL
{
    internal class TalepDAO
    {
        public void TalepEkle(KitapTalep talep)
        {
            MySqlConnection baglanti = new MySqlConnection("Server=172.21.54.253;Database=26_132430055;User ID=26_132430055;Password=İnif123.;");
            baglanti.Open();
            string sorgu = "INSERT INTO kitapTalepleri (kullaniciID, kitapAdi, yazarAdi, talepTarihi) VALUES (@p1, @p2, @p3, @p4)";
            MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@p1", talep.kullaniciID);
            komut.Parameters.AddWithValue("@p2", talep.kitapAdi);
            komut.Parameters.AddWithValue("@p3", talep.yazarAdi);
            komut.Parameters.AddWithValue("@p4", talep.talepTarihi);
            komut.ExecuteNonQuery();
            baglanti.Close();
        }
    }
}
