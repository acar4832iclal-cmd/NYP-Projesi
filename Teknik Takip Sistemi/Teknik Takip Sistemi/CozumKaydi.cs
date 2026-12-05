using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teknik_Takip_Sistemi
{


    class CozumKaydi
    {
        public string Aciklama { get; set; }
        public Personel CozumuYapanPersonel { get; set; }

        public CozumKaydi(string aciklama, Personel personel)
        {
            Aciklama = aciklama;
            CozumuYapanPersonel = personel;
        }

        public void Yazdir()
        {
            Console.WriteLine("Çözüm Açıklaması: " + Aciklama);
            Console.WriteLine("Çözümü Yapan: " + CozumuYapanPersonel.AdSoyad);
        }
    }

}
