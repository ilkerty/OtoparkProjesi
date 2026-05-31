using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace OtoparkProjesi.Entity
{
    public class Islem
    {
        public string IslemID { get; set; }
        public string Plaka { get; set; }
        public string AlanID { get; set; }
        public DateTime GirisZamani { get; set; }
        public DateTime? CikisZamani { get; set; } // Çıkış yapmadıysa boş (null) olabilir
        public float? ToplamUcret { get; set; }    // Çıkış yapmadıysa boş (null) olabilir
    }
}