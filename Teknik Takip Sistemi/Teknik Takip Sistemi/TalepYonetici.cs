using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teknik_Takip_Sistemi
{


    using System;
    using System.Collections.Generic;

    class TalepYonetici
    {
        public List<Talep> Talepler { get; set; }
        public List<Personel> Personeller { get; set; }

        int sonTalepNo = 1;

        public TalepYonetici()
        {
            Talepler = new List<Talep>();
            Personeller = new List<Personel>();

            // Bilgisayar uzmanı
            Personeller.Add(new Personel(1, "Ahmet Yılmaz",
                "Bilgisayar", "Teknik Destek"));

            // İnternet ve Ağ uzmanı
            Personeller.Add(new Personel(2, "Elif Demir",
                "İnternet ve Ağ", "Teknik Destek"));

            // Yazılım uzmanı
            Personeller.Add(new Personel(3, "Mehmet Kaya",
                "Yazılım", "Teknik Destek"));

            // Hesap ve Güvenlik uzmanı
            Personeller.Add(new Personel(4, "Zeynep Aydın",
                "Hesap ve Güvenlik", "Teknik Destek"));

            // Yazıcı uzmanı
            Personeller.Add(new Personel(5, "Burak Çelik",
                "Yazıcı ve Çevre Birimleri", "Teknik Destek"));

            // Diğer kategoriler için genel destek personeli
            Personeller.Add(new Personel(6, "Can Demir",
                "Genel Destek", "Teknik Destek"));
        }

        // Kategoriye göre personel bulma
        public Personel PersonelBul(string kategori)
        {
            for (int i = 0; i < Personeller.Count; i++)
            {
                if (Personeller[i].UzmanlikAlani == kategori)
                {
                    return Personeller[i];
                }
            }

            // Eşleşme bulunamazsa genel destek personeli atanır
            return Personeller[5];
        }

        // Yeni talep oluşturma
        public Talep TalepOlustur(string bildirenKisi, string kategori,
            string arizaTuru, string aciklama)
        {
            Personel personel = PersonelBul(kategori);

            string onerilenCozum = HazirCozumGetir(arizaTuru);

            Talep yeniTalep = new Talep(
                sonTalepNo,
                bildirenKisi,
                kategori,
                arizaTuru,
                aciklama,
                personel,
                onerilenCozum
            );

            Talepler.Add(yeniTalep);

            sonTalepNo++;

            return yeniTalep;
        }

        // Talep numarasına göre talep bulma
        public Talep TalepBul(int talepNo)
        {
            for (int i = 0; i < Talepler.Count; i++)
            {
                if (Talepler[i].TalepNo == talepNo)
                {
                    return Talepler[i];
                }
            }

            return null;
        }

        // Personelleri listeleme
        public void PersonelleriListele()
        {
            for (int i = 0; i < Personeller.Count; i++)
            {
                Personeller[i].Yazdir();
            }
        }

        // Hazır çözüm önerileri
        public string HazirCozumGetir(string arizaTuru)
        {
            string[] arizalar =
            {
            "Ekran görüntüsü gelmiyor",
            "Klavyede bazı tuşlar çalışmıyor",
            "Bilgisayar aşırı ısınıyor",
            "Wi-Fi ağına bağlanılamıyor",
            "İnternet hızı düşük",
            "İnternet bağlantısı sürekli kopuyor",
            "Excel dosyaları açılırken hata veriyor",
            "Yazılım lisans süresi dolmuş",
            "Program güncellemesi tamamlanmıyor",
            "Microsoft Word açılmıyor",
            "Kullanıcı şifresi unutuldu",
            "Hesap kilitlendi",
            "İki aşamalı doğrulama çalışmıyor",
            "Kurumsal e-posta şifresi değiştirilemiyor",
            "Yazıcı kağıt sıkıştırıyor",
            "Yazıcı soluk çıktı veriyor",
            "Tarayıcı belgeyi bilgisayara aktarmıyor",
            "Yazıcı çevrim dışı görünüyor"
        };

            string[] cozumler =
            {
            "Monitör bağlantısı ve görüntü kablosu kontrol edilmeli.",
            "Klavye bağlantısı ve tuşların fiziksel durumu kontrol edilmeli.",
            "Soğutma sistemi ve fanlar kontrol edilmeli.",
            "Wi-Fi bağlantı ayarları ve ağ bağlantısı kontrol edilmeli.",
            "Modem ve ağ bağlantı hızı kontrol edilmeli.",
            "Modem ve ağ bağlantısının kararlılığı kontrol edilmeli.",
            "Excel dosyasının biçimi ve program ayarları kontrol edilmeli.",
            "Yazılım lisansı kontrol edilmeli ve gerekirse yenilenmeli.",
            "Güncelleme ayarları ve internet bağlantısı kontrol edilmeli.",
            "Word programının kurulum ve başlangıç ayarları kontrol edilmeli.",
            "Kullanıcı kimliği doğrulanarak şifre sıfırlama işlemi yapılmalı.",
            "Hesap kilitlenme nedeni kontrol edilerek hesap açılmalı.",
            "Doğrulama ayarları ve kayıtlı cihazlar kontrol edilmeli.",
            "E-posta hesabının güvenlik ve şifre değiştirme ayarları kontrol edilmeli.",
            "Yazıcının kağıt yolu ve silindirleri kontrol edilmeli.",
            "Toner veya mürekkep seviyesi ve baskı ayarları kontrol edilmeli.",
            "Tarayıcı bağlantısı ve tarama yazılımı kontrol edilmeli.",
            "Yazıcı bağlantısı ve çevrim dışı modu kontrol edilmeli."
        };

            for (int i = 0; i < arizalar.Length; i++)
            {
                if (arizalar[i] == arizaTuru)
                {
                    return cozumler[i];
                }
            }

            return "";
        }

        // Çözüm kaydetme
        public void CozumKaydet(int talepNo, string cozumAciklamasi)
        {
            Talep talep = TalepBul(talepNo);

            if (talep != null)
            {
                CozumKaydi yeniCozum = new CozumKaydi(
                    cozumAciklamasi,
                    talep.AtananPersonel
                );

                talep.CozumEkle(yeniCozum);
            }
        }

        // Talebi kapatma
        public void TalepKapat(int talepNo)
        {
            Talep talep = TalepBul(talepNo);

            if (talep != null)
            {
                bool sonuc = talep.TalebiKapat();

                if (sonuc)
                {
                    Console.WriteLine("Talep başarıyla kapatıldı.");
                }
                else
                {
                    Console.WriteLine("Çözüm kaydı bulunmadığı için talep kapatılamaz.");
                }
            }
            else
            {
                Console.WriteLine("Talep bulunamadı.");
            }
        }

        // Talebi pasife alma
        public void TalepPasifeAl(int talepNo)
        {
            Talep talep = TalepBul(talepNo);

            if (talep != null)
            {
                talep.PasifeAl();
                Console.WriteLine("Talep pasife alındı.");
            }
            else
            {
                Console.WriteLine("Talep bulunamadı.");
            }
        }

        // Talepleri listeleme
        public void TalepleriListele()
        {
            if (Talepler.Count == 0)
            {
                Console.WriteLine("Henüz talep bulunmuyor.");
            }

            for (int i = 0; i < Talepler.Count; i++)
            {
                Talepler[i].Yazdir();
            }
        }
    }

}
