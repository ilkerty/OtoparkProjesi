using System;
using System.Data;
using MySql.Data.MySqlClient;
using OtoparkProjesi.Entity;

namespace OtoparkProjesi.DAL
{
    public class IslemDAL
    {
        // KENDİ ŞİFRENİ YAZMAYI UNUTMA
        private string baglantiCumlesi = "Server=localhost;Database=merkez_otopark;Uid=root;Pwd=12345678;AllowPublicKeyRetrieval=True;";

        // Tüm işlemleri (içerideki ve çıkmış araçları) listeler
        public DataTable TumIslemleriGetir()
        {
            using (MySqlConnection conn = new MySqlConnection(baglantiCumlesi))
            {
                MySqlCommand cmd = new MySqlCommand("oto_IslemlerHepsi", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Aracı otoparka alır (Trigger sayesinde park yeri otomatik DOLU olur)
        public bool IslemEkle(Islem islem)
        {
            using (MySqlConnection conn = new MySqlConnection(baglantiCumlesi))
            {
                MySqlCommand cmd = new MySqlCommand("oto_IslemEkle", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("id", islem.IslemID);
                cmd.Parameters.AddWithValue("plk", islem.Plaka);
                cmd.Parameters.AddWithValue("alan", islem.AlanID);
                cmd.Parameters.AddWithValue("giris", islem.GirisZamani);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Araç çıkışını yapar ve ücreti yazar (Trigger sayesinde park yeri otomatik BOŞ olur)
        public bool IslemCikisYap(string islemId, DateTime cikisZamani, float ucret)
        {
            using (MySqlConnection conn = new MySqlConnection(baglantiCumlesi))
            {
                MySqlCommand cmd = new MySqlCommand("oto_IslemCikisGuncelle", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("id", islemId);
                cmd.Parameters.AddWithValue("cikis", cikisZamani);
                cmd.Parameters.AddWithValue("ucret", ucret);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        
    }
}