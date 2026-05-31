using System;
using System.Windows.Forms;
using OtoparkProjesi.BLL;
using OtoparkProjesi.Entity;

namespace OtoparkProjesi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        MusteriBLL bll = new MusteriBLL();

        // Form yüklendiğinde listeyi getir
        private void Form1_Load(object sender, EventArgs e)
        {
            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            dataGridView1.DataSource = bll.MusteriListesi();
        }

        // Kaydet Butonuna tıklandığında
        private void btnEkle_Click(object sender, EventArgs e)
        {
            Musteri yeniMusteri = new Musteri();
            yeniMusteri.MusteriID = Guid.NewGuid().ToString().Substring(0, 8);
            yeniMusteri.Ad = txtAd.Text;
            yeniMusteri.Soyad = txtSoyad.Text;
            yeniMusteri.Telefon = txtTelefon.Text;
            yeniMusteri.Mail = txtMail.Text;

            bool basariliMi = bll.MusteriKaydet(yeniMusteri);

            if (basariliMi)
            {
                // BÜYÜK DOKUNUŞ: Müşteri eklendiğine göre, onun aracını da veritabanına kaydet!
                bll.AracKaydet(txtPlaka.Text, yeniMusteri.MusteriID);

                MessageBox.Show("Müşteri ve Araç başarıyla eklendi! Park ekranına geçiliyor...");
                IslemForm parkEkranı = new IslemForm(txtPlaka.Text);
                parkEkranı.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kayıt başarısız! Lütfen alanları boş bırakmayın.");
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            ListeyiYenile();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void txtAd_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTelefon_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPlaka_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtSoyad_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMail_TextChanged(object sender, EventArgs e)
        {

        }
    }
}