using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teknik_Destek_Talep_Takip_Sistemi_Form
{
    class TalepYonetici
    {
        private List<Talep> talepler;
        private List<Personel> personeller;
        private int sonrakiTalepNo;

        public TalepYonetici()
        {
            talepler = new List<Talep>();
            personeller = new List<Personel>();

            sonrakiTalepNo = 1001;

            OrnekPersonelleriEkle();
        }

        private void OrnekPersonelleriEkle()
        {
            personeller.Add(new Personel(101, "Ahmet Yılmaz", "Bilgisayar"));
            personeller.Add(new Personel(102, "Ayşe Demir", "İnternet ve Ağ"));
            personeller.Add(new Personel(103, "Mehmet Kaya", "Yazılım"));
            personeller.Add(new Personel(104, "Zeynep Çelik", "Hesap ve Güvenlik"));
            personeller.Add(new Personel(105, "Can Arslan", "Yazıcı ve Çevre Birimleri"));
            personeller.Add(new Personel(106, "Deniz Aydın", "Diğer"));
        }

        public Talep? YeniTalepOlustur(string adSoyad,
            string kategori, string aciklama)
        {
            foreach (Talep talep in talepler)
            {
                bool ayniKisi = talep.AdSoyad.Trim().ToLowerInvariant()
                    == adSoyad.Trim().ToLowerInvariant();

                bool ayniKategori = talep.UrunKategorisi
                    == kategori;

                bool ayniAciklama = talep.Aciklama.Trim().ToLowerInvariant()
                    == aciklama.Trim().ToLowerInvariant();

                if (ayniKisi && ayniKategori && ayniAciklama)
                {
                    Console.WriteLine("Bu sorun için mevcut bir talebiniz var.");
                    Console.WriteLine("Mevcut talep numaranız: " + talep.TalepNo);

                    return null;
                }
            }

            Talep yeniTalep = new Talep(
                sonrakiTalepNo,
                adSoyad,
                kategori,
                aciklama
            );

            talepler.Add(yeniTalep);
            sonrakiTalepNo++;

            return yeniTalep;
        }

        public Talep? TalepAra(int talepNo)
        {
            foreach (Talep talep in talepler)
            {
                if (talep.TalepNo == talepNo)
                {
                    return talep;
                }
            }

            return null;
        }

        public void TalepleriListele()
        {
            if (talepler.Count == 0)
            {
                Console.WriteLine("Henüz talep bulunmamaktadır.");
                return;
            }

            foreach (Talep talep in talepler)
            {
                talep.BilgileriYazdir();
            }
        }

        private Personel PersonelBul(string kategori)
        {
            foreach (Personel personel in personeller)
            {
                if (personel.UzmanlikAlani == kategori)
                {
                    return personel;
                }
            }

            return personeller[personeller.Count - 1];
        }

        private string CozumAciklamasiOlustur(string kategori)
        {
            if (kategori == "Bilgisayar")
            {
                return "Bilgisayar sorunu incelendi ve gerekli işlem yapılarak giderildi.";
            }
            else if (kategori == "İnternet ve Ağ")
            {
                return "Ağ bağlantısı kontrol edildi ve bağlantı sorunu giderildi.";
            }
            else if (kategori == "Yazılım")
            {
                return "Yazılım hatası incelendi ve gerekli düzenleme yapıldı.";
            }
            else if (kategori == "Hesap ve Güvenlik")
            {
                return "Hesap ve güvenlik ayarları kontrol edildi, sorun giderildi.";
            }
            else if (kategori == "Yazıcı ve Çevre Birimleri")
            {
                return "Cihaz bağlantısı ve ayarları kontrol edilerek sorun giderildi.";
            }

            return "Talep incelendi ve gerekli teknik destek sağlandı.";
        }

        public void OrnekSureciIlerlet()
        {
            foreach (Talep talep in talepler)
            {
                if (talep.Durum == "Açık")
                {
                    Personel personel = PersonelBul(talep.UrunKategorisi);
                    talep.IncelemeyeAl(personel);
                }
                else if (talep.Durum == "İnceleniyor")
                {
                    string cozum = CozumAciklamasiOlustur(talep.UrunKategorisi);
                    talep.CozumOlustur(cozum);
                }
            }
        }
        public List<Talep> TalepleriGetir()
        {
            return talepler;
        }
        public void TalepSil(int talepNo)
        {
            Talep? talep = TalepAra(talepNo);

            if (talep != null)
            {
                talepler.Remove(talep);
            }
        }
        public void SecilenTalebiIlerlet(Talep talep)
        {
            if (talep.Durum == "Açık")
            {
                Personel personel = PersonelBul(talep.UrunKategorisi);
                talep.IncelemeyeAl(personel);
            }
            else if (talep.Durum == "İnceleniyor")
            {
                string cozum = CozumAciklamasiOlustur(talep.UrunKategorisi);
                talep.CozumOlustur(cozum);
            }
        }
    }
}
