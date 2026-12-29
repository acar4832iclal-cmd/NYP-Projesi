using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teknik_Takip_Sistemi
{

    using System;
    using System.Collections.Generic;

    using System.Text;

    class Talep
    {
        public int TalepNo { get; private set; }
        public string AdSoyad { get; private set; }
        public string UrunKategorisi { get; private set; }
        public string Aciklama { get; private set; }
        public string Durum { get; private set; }

        public Personel? AtananPersonel { get; private set; }
        public CozumKaydi? Cozum { get; private set; }

        public Talep(int talepNo, string adSoyad,
            string urunKategorisi, string aciklama)
        {
            TalepNo = talepNo;
            AdSoyad = adSoyad;
            UrunKategorisi = urunKategorisi;
            Aciklama = aciklama;

            Durum = "Açık";
        }

        public void IncelemeyeAl(Personel personel)
        {
            AtananPersonel = personel;
            Durum = "İnceleniyor";
        }

        public void CozumOlustur(string cozumAciklamasi)
        {
            if (AtananPersonel != null)
            {
                Cozum = new CozumKaydi(cozumAciklamasi, AtananPersonel);
                Durum = "Çözüldü";
            }
        }

        public void BilgileriYazdir()
        {
            Console.WriteLine("----------------------------------");
            Console.WriteLine("Talep No: " + TalepNo);
            Console.WriteLine("Ad Soyad: " + AdSoyad);
            Console.WriteLine("Kategori: " + UrunKategorisi);
            Console.WriteLine("Açıklama: " + Aciklama);
            Console.WriteLine("Durum: " + Durum);

            if (AtananPersonel != null)
            {
                Console.WriteLine("Teknik Personel: " + AtananPersonel.AdSoyad);
            }

            if (Cozum != null)
            {
                Console.WriteLine("Çözüm Açıklaması: " + Cozum.CozumAciklamasi);
                Console.WriteLine("Çözen Personel: " + Cozum.CozenPersonel.AdSoyad);
            }

            Console.WriteLine("----------------------------------");
        }
    }

}
