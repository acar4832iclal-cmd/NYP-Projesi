
using System.Collections.Generic;
using Teknik_Destek_Talep_Takip_Sistemi_Form.DAL;
using Teknik_Destek_Talep_Takip_Sistemi_Form.Models;

namespace Teknik_Destek_Talep_Takip_Sistemi_Form.BLL
{
    class TalepYonetici
    {
        private TalepDAL talepDAL;

        public TalepYonetici()
        {
            talepDAL = new TalepDAL();
        }

        public Talep YeniTalepOlustur(
            string adSoyad,
            string kategori,
            string aciklama)
        {
            List<Talep> talepler = talepDAL.TalepleriGetir();

            foreach (Talep talep in talepler)
            {
                bool ayniKisi =
                    talep.AdSoyad.Trim().ToLowerInvariant() ==
                    adSoyad.Trim().ToLowerInvariant();

                bool ayniKategori =
                    talep.UrunKategorisi == kategori;

                bool ayniAciklama =
                    talep.Aciklama.Trim().ToLowerInvariant() ==
                    aciklama.Trim().ToLowerInvariant();

                if (ayniKisi && ayniKategori && ayniAciklama)
                {
                    return null;
                }
            }

            Talep yeniTalep = new Talep(
                0,
                adSoyad,
                kategori,
                aciklama
            );

            int yeniTalepNo = talepDAL.TalepEkle(yeniTalep);

            return new Talep(
                yeniTalepNo,
                adSoyad,
                kategori,
                aciklama
            );
        }

        public Talep TalepAra(int talepNo)
        {
            return talepDAL.TalepAra(talepNo);
        }

        public List<Talep> TalepleriGetir()
        {
            return talepDAL.TalepleriGetir();
        }

        public void TalepSil(int talepNo)
        {
            talepDAL.TalepSil(talepNo);
        }

        private Personel PersonelBul(string kategori)
        {
            return talepDAL.PersonelBul(kategori);
        }

        private string CozumAciklamasiOlustur(string kategori)
        {
            if (kategori == "Bilgisayar")
                return "Bilgisayar sorunu incelendi ve gerekli işlem yapılarak giderildi.";
            else if (kategori == "İnternet ve Ağ")
                return "Ağ bağlantısı kontrol edildi ve bağlantı sorunu giderildi.";
            else if (kategori == "Yazılım")
                return "Yazılım hatası incelendi ve gerekli düzenleme yapıldı.";
            else if (kategori == "Hesap ve Güvenlik")
                return "Hesap ve güvenlik ayarları kontrol edildi, sorun giderildi.";
            else if (kategori == "Yazıcı ve Çevre Birimleri")
                return "Cihaz bağlantısı ve ayarları kontrol edilerek sorun giderildi.";

            return "Talep incelendi ve gerekli teknik destek sağlandı.";
        }


        public bool SecilenTalebiIlerlet(Talep talep)
        {
            if (talep.Durum == "Açık")
            {
                Personel personel = PersonelBul(talep.UrunKategorisi);

                if (personel == null)
                {
                    return false;
                }

                talepDAL.TalebiIncelemeyeAl(
                    talep.TalepNo,
                    personel.PersonelNo
                );

                return true;
            }
            else if (talep.Durum == "İnceleniyor")
            {
                string cozum = CozumAciklamasiOlustur(talep.UrunKategorisi);

                talepDAL.CozumKaydet(
                    talep.TalepNo,
                    cozum
                );

                return true;
            }

            return false;
        }


    }
}

