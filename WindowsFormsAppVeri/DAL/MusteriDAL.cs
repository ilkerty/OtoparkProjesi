using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using MySql.Data.MySqlClient;
using OtoparkProjesi.Entity; // Entity klasörünü kullanmak için

namespace OtoparkProjesi.DAL
{
    public class MusteriDAL
    {
        // Kendi MySQL şifreni buraya yazmalısın
        private string baglantiCumlesi = "Server=localhost;Database=merkez_otopark;Uid=root;Pwd=12345678;AllowPublicKeyRetrieval=True;";

        // Müşterileri Listeleme Metodu (Stored Procedure Çağırır)
        public DataTable MusterileriGetir()
        {
            using (MySqlConnection conn = new MySqlConnection(baglantiCumlesi))
            {
                // SQL komutu yerine SP adını yazıyoruz
                MySqlCommand cmd = new MySqlCommand("oto_MusterilerHepsi", conn);
                cmd.CommandType = CommandType.StoredProcedure; // SP kullandığımızı belirtiyoruz

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Müşteri Ekleme Metodu (Stored Procedure Çağırır)
        public bool MusteriEkle(Musteri m)
        {
            using (MySqlConnection conn = new MySqlConnection(baglantiCumlesi))
            {
                MySqlCommand cmd = new MySqlCommand("oto_MusteriEkle", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                // SP içindeki parametrelere değerleri gönderiyoruz
                cmd.Parameters.AddWithValue("id", m.MusteriID);
                cmd.Parameters.AddWithValue("ad", m.Ad);
                cmd.Parameters.AddWithValue("soy", m.Soyad);
                cmd.Parameters.AddWithValue("tel", m.Telefon);
                cmd.Parameters.AddWithValue("mail", m.Mail);

                conn.Open();
                int sonuc = cmd.ExecuteNonQuery();
                return sonuc > 0; // Eğer 1 satır bile etkilendiyse true döner
            }
        }
        public void AracEkle(string plaka, string musteriId)
        {
            using (MySqlConnection conn = new MySqlConnection(baglantiCumlesi))
            {
                MySqlCommand cmd = new MySqlCommand("oto_AracEkle", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("plaka_param", plaka);
                cmd.Parameters.AddWithValue("musteri_id_param", musteriId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
