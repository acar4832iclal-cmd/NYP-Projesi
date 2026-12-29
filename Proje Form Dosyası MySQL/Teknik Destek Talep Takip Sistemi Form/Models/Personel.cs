using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teknik_Destek_Talep_Takip_Sistemi_Form.Models
{
    class Personel
    {
        public int PersonelNo { get; set; }
        public string AdSoyad { get; set; }
        public string UzmanlikAlani { get; set; }

        public Personel(int personelNo, string adSoyad, string uzmanlikAlani)
        {
            PersonelNo = personelNo;
            AdSoyad = adSoyad;
            UzmanlikAlani = uzmanlikAlani;
        }
    }
}
