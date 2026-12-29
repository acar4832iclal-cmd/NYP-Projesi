using System;

namespace Teknik_Destek_Talep_Takip_Sistemi_Form.Models
{

    class Talep
    {
        public int TalepNo { get; private set; }
        public string AdSoyad { get; private set; }
        public string UrunKategorisi { get; private set; }
        public string Aciklama { get; private set; }
        public string Durum { get; private set; }

        public Personel? AtananPersonel { get; private set; }
        public CozumKaydi? Cozum { get; private set; }

        // Yeni talep oluşturmak için
        public Talep(int talepNo, string adSoyad,
            string urunKategorisi, string aciklama)
        {
            TalepNo = talepNo;
            AdSoyad = adSoyad;
            UrunKategorisi = urunKategorisi;
            Aciklama = aciklama;
            Durum = "Açık";
        }

        // Veritabanından gelen talebi oluşturmak için
        public Talep(int talepNo, string adSoyad,
            string urunKategorisi, string aciklama,
            string durum, Personel? personel,
            CozumKaydi? cozum)
        {
            TalepNo = talepNo;
            AdSoyad = adSoyad;
            UrunKategorisi = urunKategorisi;
            Aciklama = aciklama;
            Durum = durum;
            AtananPersonel = personel;
            Cozum = cozum;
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
