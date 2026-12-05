using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teknik_Takip_Sistemi
{

    using System;
    using System.Collections.Generic;

    class Talep
    {
        public int TalepNo { get; set; }
        public string BildirenKisi { get; set; }
        public string Kategori { get; set; }
        public string ArizaTuru { get; set; }
        public string Aciklama { get; set; }
        public string Durum { get; set; }
        public string OnerilenCozum { get; set; }

        public Personel AtananPersonel { get; set; }

        public List<CozumKaydi> CozumKayitlari { get; set; }

        public Talep(int talepNo, string bildirenKisi, string kategori,
            string arizaTuru, string aciklama, Personel personel,
            string onerilenCozum)
        {
            TalepNo = talepNo;
            BildirenKisi = bildirenKisi;
            Kategori = kategori;
            ArizaTuru = arizaTuru;
            Aciklama = aciklama;
            AtananPersonel = personel;
            OnerilenCozum = onerilenCozum;
            Durum = "Beklemede";

            CozumKayitlari = new List<CozumKaydi>();
        }

        public void PersonelAta(Personel personel)
        {
            AtananPersonel = personel;
        }

        public void CozumEkle(CozumKaydi cozum)
        {
            CozumKayitlari.Add(cozum);
            Durum = "Çözüldü";
        }

        public bool TalebiKapat()
        {
            if (CozumKayitlari.Count > 0)
            {
                Durum = "Kapalı";
                return true;
            }

            return false;
        }

        public void PasifeAl()
        {
            Durum = "Pasif";
        }

        public void Yazdir()
        {
            Console.WriteLine("\n-------------------------");
            Console.WriteLine("Talep No: " + TalepNo);
            Console.WriteLine("Bildiren Kişi: " + BildirenKisi);
            Console.WriteLine("Kategori: " + Kategori);
            Console.WriteLine("Arıza Türü: " + ArizaTuru);
            Console.WriteLine("Açıklama: " + Aciklama);
            Console.WriteLine("Durum: " + Durum);

            if (AtananPersonel != null)
            {
                Console.WriteLine("Atanan Personel: " + AtananPersonel.AdSoyad);
                Console.WriteLine("Uzmanlık Alanı: " + AtananPersonel.UzmanlikAlani);
            }

            if (OnerilenCozum != "")
            {
                Console.WriteLine("Önerilen Çözüm: " + OnerilenCozum);
            }

            if (CozumKayitlari.Count > 0)
            {
                Console.WriteLine("\nÇözüm Kayıtları:");

                for (int i = 0; i < CozumKayitlari.Count; i++)
                {
                    CozumKayitlari[i].Yazdir();
                }
            }

            Console.WriteLine("-------------------------");
        }
    }

}
