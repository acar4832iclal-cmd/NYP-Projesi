using System;
using System.Text;
using Teknik_Takip_Sistemi;

namespace TeknikDestekSistemi;

using System;
using System.Text;



using System.Text;


class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        TalepYonetici sistem = new TalepYonetici();

        bool devamEt = true;

        while (devamEt)
        {
            Console.WriteLine("\n===== TEKNİK DESTEK SİSTEMİ =====");
            Console.WriteLine("1. Yeni talep oluştur");
            Console.WriteLine("2. Taleplerimi listele");
            Console.WriteLine("3. Talep ara");
            Console.WriteLine("4. Örnek süreci ilerlet (Test)");
            Console.WriteLine("5. Çıkış");

            Console.Write("Seçiminiz: ");
            string? secim = Console.ReadLine();

            switch (secim)
            {
                case "1":
                    TalepOlustur(sistem);
                    break;

                case "2":
                    sistem.TalepleriListele();
                    break;

                case "3":
                    TalepAra(sistem);
                    break;

                case "4":
                    sistem.OrnekSureciIlerlet();
                    Console.WriteLine("Örnek süreç bir aşama ilerletildi.");
                    break;

                case "5":
                    devamEt = false;
                    Console.WriteLine("Program kapatıldı.");
                    break;

                default:
                    Console.WriteLine("Geçersiz seçim.");
                    break;
            }

            if (devamEt)
            {
                Console.WriteLine("\nDevam etmek için Enter'a basın.");
                Console.ReadLine();
            }
        }
    }

    static void TalepOlustur(TalepYonetici sistem)
    {
        Console.Write("Ad Soyad: ");
        string? adSoyad = Console.ReadLine();

        Console.WriteLine("\nKategori seçin:");
        Console.WriteLine("1. Bilgisayar");
        Console.WriteLine("2. İnternet ve Ağ");
        Console.WriteLine("3. Yazılım");
        Console.WriteLine("4. Hesap ve Güvenlik");
        Console.WriteLine("5. Yazıcı ve Çevre Birimleri");
        Console.WriteLine("6. Diğer");

        Console.Write("Seçiminiz: ");
        string? secim = Console.ReadLine();

        string kategori = "";

        switch (secim)
        {
            case "1":
                kategori = "Bilgisayar";
                break;
            case "2":
                kategori = "İnternet ve Ağ";
                break;
            case "3":
                kategori = "Yazılım";
                break;
            case "4":
                kategori = "Hesap ve Güvenlik";
                break;
            case "5":
                kategori = "Yazıcı ve Çevre Birimleri";
                break;
            case "6":
                kategori = "Diğer";
                break;
            default:
                Console.WriteLine("Geçersiz kategori seçimi.");
                return;
        }

        Console.Write("Sorun açıklaması: ");
        string? aciklama = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(adSoyad) ||
            string.IsNullOrWhiteSpace(aciklama))
        {
            Console.WriteLine("Zorunlu alanlar boş bırakılamaz.");
            return;
        }

        Talep? yeniTalep = sistem.YeniTalepOlustur(
            adSoyad,
            kategori,
            aciklama
        );

        if (yeniTalep != null)
        {
            Console.WriteLine("Talebiniz oluşturuldu.");
            Console.WriteLine("Talep numaranız: " + yeniTalep.TalepNo);
        }
    }

    static void TalepAra(TalepYonetici sistem)
    {
        Console.Write("Talep numarası: ");
        string? giris = Console.ReadLine();

        if (int.TryParse(giris, out int talepNo))
        {
            Talep? talep = sistem.TalepAra(talepNo);

            if (talep != null)
            {
                talep.BilgileriYazdir();
            }
            else
            {
                Console.WriteLine("Talep bulunamadı.");
            }
        }
        else
        {
            Console.WriteLine("Geçerli bir talep numarası girin.");
        }
    }
}
