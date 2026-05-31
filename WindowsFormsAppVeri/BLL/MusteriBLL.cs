using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using OtoparkProjesi.DAL;
using OtoparkProjesi.Entity;

namespace OtoparkProjesi.BLL
{
    public class MusteriBLL
    {
        MusteriDAL dal = new MusteriDAL();

        public DataTable MusteriListesi()
        {
            return dal.MusterileriGetir();
        }

        public bool MusteriKaydet(Musteri m)
        {
            // İş Kuralı: Ad veya Soyad boş olamaz!
            if (string.IsNullOrWhiteSpace(m.Ad) || string.IsNullOrWhiteSpace(m.Soyad))
            {
                return false;
            }
            // Kontrolden geçerse DAL'a gönder
            return dal.MusteriEkle(m);
        }
        public void AracKaydet(string plaka, string musteriId)
        {
            if (!string.IsNullOrWhiteSpace(plaka))
            {
                dal.AracEkle(plaka, musteriId);
            }
        }
    }
}
