using System;
using System.Drawing;
using System.Windows.Forms;
using OtoparkProjesi.BLL;
using OtoparkProjesi.Entity;

namespace OtoparkProjesi
{
    public partial class IslemForm : Form
    {
        string aktifPlaka = ""; // Form1'den gelen plaka
        IslemBLL islemBll = new IslemBLL();

        // Müşteri ekranından plakayı içeri alıyoruz
        public IslemForm(string gelenPlaka)
        {
            InitializeComponent();
            aktifPlaka = gelenPlaka;
        }

        private void IslemForm_Load(object sender, EventArgs e)
        {
            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            dataGridView1.DataSource = islemBll.IslemListesi();

            // 1. Önce tüm park yeri butonlarını (içinde "-" işareti olanları) Yeşil yap
            foreach (Control item in this.Controls)
            {
                if (item is Button && item.Text.Contains("-"))
                {
                    item.BackColor = Color.Green;
                }
            }

            // 2. Tabloyu gez, çıkış yapmamış (içerideki) araçların park yerlerini Kırmızı yap
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // Boş satırları atla
                if (row.Cells["islem_id"].Value != null)
                {
                    // Çıkış zamanı boşsa bu araç hala içeridedir
                    if (row.Cells["cikis_zamani"].Value == DBNull.Value || string.IsNullOrWhiteSpace(row.Cells["cikis_zamani"].Value.ToString()))
                    {
                        string doluAlan = row.Cells["alan_id"].Value.ToString();

                        // İçerideki aracın alan adını taşıyan butonu bul ve Kırmızı yap
                        foreach (Control item in this.Controls)
                        {
                            if (item is Button && item.Text == doluAlan)
                            {
                                item.BackColor = Color.Red;
                            }
                        }
                    }
                }
            }
        }

        // --- PARK YERİ (YEŞİL/KIRMIZI) BUTONLARI İÇİN KOD ---
        private void ParkYeri_Click(object sender, EventArgs e)
        {
            Button tiklananButon = (Button)sender;
            string secilenAlan = tiklananButon.Text;

            if (tiklananButon.BackColor == Color.Red)
            {
                MessageBox.Show("Hata: Bu park alanı şu an dolu! Lütfen boş (yeşil) bir yer seçin.");
                return;
            }

            // --- YENİ KURAL: 1 Araç sadece 1 yere park edebilir ---
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["plaka"].Value != null && row.Cells["plaka"].Value.ToString() == aktifPlaka)
                {
                    // Eğer tablodaki plaka bizim plakaysa VE çıkış yapmamışsa (içerideyse)
                    if (row.Cells["cikis_zamani"].Value == DBNull.Value || string.IsNullOrWhiteSpace(row.Cells["cikis_zamani"].Value.ToString()))
                    {
                        MessageBox.Show($"Hata: {aktifPlaka} plakalı araç zaten otoparkta! Önce mevcut aracın çıkışını yapmalısınız.");
                        return; // Kodu kes, park etme!
                    }
                }
            }

            Islem yeniIslem = new Islem();
            yeniIslem.IslemID = Guid.NewGuid().ToString().Substring(0, 8);
            yeniIslem.Plaka = aktifPlaka;
            yeniIslem.AlanID = secilenAlan;
            yeniIslem.GirisZamani = DateTime.Now;

            bool basariliMi = islemBll.AracGirisYap(yeniIslem);

            if (basariliMi)
            {
                tiklananButon.BackColor = Color.Red;
                MessageBox.Show($"{aktifPlaka} plakalı araç {secilenAlan} noktasına başarıyla park edildi!");
                ListeyiYenile();
            }
        }

        // --- ÇIKIŞ YAP BUTONU İÇİN KOD ---
        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                if (dataGridView1.CurrentRow.Cells["cikis_zamani"].Value != DBNull.Value)
                {
                    MessageBox.Show("Bu araç zaten otoparktan çıkış yapmış!");
                    return;
                }

                string seciliIslemID = dataGridView1.CurrentRow.Cells["islem_id"].Value.ToString();
                DateTime giris = Convert.ToDateTime(dataGridView1.CurrentRow.Cells["giris_zamani"].Value);

                bool cikisBasarili = islemBll.AracCikisYap(seciliIslemID, giris);

                if (cikisBasarili)
                {
                    MessageBox.Show("Araç çıkışı yapıldı! Park alanı tekrar Boşaltıldı.");
                    ListeyiYenile();
                }
            }
            else
            {
                MessageBox.Show("Lütfen çıkış yapılacak aracı listeden seçin.");
            }
        }
    }
}