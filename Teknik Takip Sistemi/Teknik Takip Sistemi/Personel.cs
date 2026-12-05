using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teknik_Takip_Sistemi
{



    public class Personel
    {
        public int PersonelNo { get; set; }
        public string AdSoyad { get; set; }
        public string UzmanlikAlani { get; set; }
        public string Birim { get; set; }

        public Personel(int personelNo, string adSoyad, string uzmanlikAlani, string birim)
        {
            PersonelNo = personelNo;
            AdSoyad = adSoyad;
            UzmanlikAlani = uzmanlikAlani;
            Birim = birim;
        }

        public void Yazdir()
        {
            Console.WriteLine("Personel No: " + PersonelNo);
            Console.WriteLine("Ad Soyad: " + AdSoyad);
            Console.WriteLine("Uzmanlık Alanı: " + UzmanlikAlani);
            Console.WriteLine("Birim: " + Birim);
            Console.WriteLine("-------------------------");
        }
    }

}
