using System;
using System.Data;
using OtoparkProjesi.DAL;
using OtoparkProjesi.Entity;

namespace OtoparkProjesi.BLL
{
    public class IslemBLL
    {
        IslemDAL dal = new IslemDAL();

        public DataTable IslemListesi()
        {
            return dal.TumIslemleriGetir();
        }

        // Araç Giriş Kontrolü
        public bool AracGirisYap(Islem islem)
        {
            // Plaka veya Alan seçilmemişse işlemi reddet
            if (string.IsNullOrWhiteSpace(islem.Plaka) || string.IsNullOrWhiteSpace(islem.AlanID))
            {
                return false;
            }
            return dal.IslemEkle(islem);
        }

        // Araç Çıkış ve Ücret Hesaplama Kontrolü
        public bool AracCikisYap(string islemId, DateTime girisZamani)
        {
            DateTime cikisZamani = DateTime.Now; // Çıkış anındaki saat

            // Kalınan süreyi hesapla
            TimeSpan kalinanSure = cikisZamani - girisZamani;
            int saat = (int)Math.Ceiling(kalinanSure.TotalHours);

            // 1 saatten az kalmışsa bile en az 1 saat (50 TL) sayılsın
            if (saat == 0) saat = 1;

            float toplamUcret = saat * 50.0f; // Saati 50 TL'den hesaplıyoruz

            // Hesaplanan verileri veritabanına gönder
            return dal.IslemCikisYap(islemId, cikisZamani, toplamUcret);
        }
    }
}