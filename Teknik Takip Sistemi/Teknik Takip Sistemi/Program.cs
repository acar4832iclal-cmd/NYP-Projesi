using System;
using Teknik_Takip_Sistemi;


using System;

class Program
{
    static void Main(string[] args)
    {
        TalepYonetici yonetici = new TalepYonetici();

        int secim = 0;

        while (secim != 7)
        {
            Console.Clear();

            Console.WriteLine("===== TEKNİK DESTEK TALEP TAKİP SİSTEMİ =====");
            Console.WriteLine("1- Yeni Talep Oluştur");
            Console.WriteLine("2- Talepleri Listele");
            Console.WriteLine("3- Talep Ara");
            Console.WriteLine("4- Çözüm Kaydet");
            Console.WriteLine("5- Talep Kapat");
            Console.WriteLine("6- Talebi Pasife Al");
            Console.WriteLine("7- Çıkış");
            Console.Write("\nSeçiminiz: ");

            secim = int.Parse(Console.ReadLine());

            if (secim == 1)
            {
                Console.Clear();

                Console.Write("Talebi Bildiren Kişinin Adı: ");
                string ad = Console.ReadLine();

                Console.WriteLine("\n===== KATEGORİLER =====");
                Console.WriteLine("1- Bilgisayar");
                Console.WriteLine("2- İnternet ve Ağ");
                Console.WriteLine("3- Yazılım");
                Console.WriteLine("4- Hesap ve Güvenlik");
                Console.WriteLine("5- Yazıcı ve Çevre Birimleri");
                Console.WriteLine("6- Diğer");
                Console.Write("\nKategori seçiniz: ");

                int kategoriSecim = int.Parse(Console.ReadLine());

                string kategori = "";
                string arizaTuru = "";

                if (kategoriSecim == 1)
                {
                    kategori = "Bilgisayar";
                }
                else if (kategoriSecim == 2)
                {
                    kategori = "İnternet ve Ağ";
                }
                else if (kategoriSecim == 3)
                {
                    kategori = "Yazılım";
                }
                else if (kategoriSecim == 4)
                {
                    kategori = "Hesap ve Güvenlik";
                }
                else if (kategoriSecim == 5)
                {
                    kategori = "Yazıcı ve Çevre Birimleri";
                }
                else if (kategoriSecim == 6)
                {
                    Console.Write("Kategori adını giriniz: ");
                    kategori = Console.ReadLine();

                    Console.Write("Sorununuzu açıklayınız: ");
                    arizaTuru = Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("Geçersiz kategori seçimi.");
                    Console.ReadKey();
                    continue;
                }

                // Diğer dışındaki kategorilerde arıza türü seçilir
                if (kategoriSecim != 6)
                {
                    arizaTuru = ArizaTuruSec(kategori);
                }

                Console.Write("\nEk açıklama giriniz: ");
                string aciklama = Console.ReadLine();

                Talep yeniTalep = yonetici.TalepOlustur(
                    ad,
                    kategori,
                    arizaTuru,
                    aciklama
                );

                Console.WriteLine("\nTalep başarıyla oluşturuldu!");
                Console.WriteLine("Talep No: " + yeniTalep.TalepNo);
                Console.WriteLine("Kategori: " + yeniTalep.Kategori);
                Console.WriteLine("Arıza: " + yeniTalep.ArizaTuru);
                Console.WriteLine("Atanan Personel: " + yeniTalep.AtananPersonel.AdSoyad);
                Console.WriteLine("Uzmanlık Alanı: " + yeniTalep.AtananPersonel.UzmanlikAlani);

                if (yeniTalep.OnerilenCozum != "")
                {
                    Console.WriteLine("\nOtomatik Çözüm Önerisi:");
                    Console.WriteLine(yeniTalep.OnerilenCozum);
                }

                Console.ReadKey();
            }
            else if (secim == 2)
            {
                Console.Clear();
                yonetici.TalepleriListele();
                Console.ReadKey();
            }
            else if (secim == 3)
            {
                Console.Clear();

                Console.Write("Aranacak Talep No: ");
                int no = int.Parse(Console.ReadLine());

                Talep talep = yonetici.TalepBul(no);

                if (talep != null)
                {
                    talep.Yazdir();
                }
                else
                {
                    Console.WriteLine("Talep bulunamadı.");
                }

                Console.ReadKey();
            }
            else if (secim == 4)
            {
                Console.Clear();

                Console.Write("Çözüm kaydedilecek Talep No: ");
                int no = int.Parse(Console.ReadLine());

                Talep talep = yonetici.TalepBul(no);

                if (talep != null)
                {
                    if (talep.OnerilenCozum != "")
                    {
                        Console.WriteLine("\nHazır çözüm önerisi:");
                        Console.WriteLine(talep.OnerilenCozum);

                        Console.Write("Bu çözüm açıklamasını kaydetmek istiyor musunuz? (E/H): ");
                        string cevap = Console.ReadLine();

                        if (cevap.ToUpper() == "E")
                        {
                            yonetici.CozumKaydet(no, talep.OnerilenCozum);
                            Console.WriteLine("Çözüm kaydedildi.");
                        }
                        else
                        {
                            Console.Write("Gerçekleştirilen çözümü yazınız: ");
                            string cozum = Console.ReadLine();

                            yonetici.CozumKaydet(no, cozum);
                            Console.WriteLine("Çözüm kaydedildi.");
                        }
                    }
                    else
                    {
                        Console.Write("Gerçekleştirilen çözümü yazınız: ");
                        string cozum = Console.ReadLine();

                        yonetici.CozumKaydet(no, cozum);
                        Console.WriteLine("Çözüm kaydedildi.");
                    }
                }
                else
                {
                    Console.WriteLine("Talep bulunamadı.");
                }

                Console.ReadKey();
            }
            else if (secim == 5)
            {
                Console.Clear();

                Console.Write("Kapatılacak Talep No: ");
                int no = int.Parse(Console.ReadLine());

                yonetici.TalepKapat(no);

                Console.ReadKey();
            }
            else if (secim == 6)
            {
                Console.Clear();

                Console.Write("Pasife alınacak Talep No: ");
                int no = int.Parse(Console.ReadLine());

                yonetici.TalepPasifeAl(no);

                Console.ReadKey();
            }
            else if (secim == 7)
            {
                Console.WriteLine("Programdan çıkılıyor...");
            }
            else
            {
                Console.WriteLine("Geçersiz seçim.");
                Console.ReadKey();
            }
        }
    }

    // Kategoriye göre arıza türlerini gösterme
    static string ArizaTuruSec(string kategori)
    {
        string[] bilgisayar =
        {
            "Ekran görüntüsü gelmiyor",
            "Klavyede bazı tuşlar çalışmıyor",
            "Bilgisayar aşırı ısınıyor"
        };

        string[] internet =
        {
            "Wi-Fi ağına bağlanılamıyor",
            "İnternet hızı düşük",
            "İnternet bağlantısı sürekli kopuyor"
        };

        string[] yazilim =
        {
            "Excel dosyaları açılırken hata veriyor",
            "Yazılım lisans süresi dolmuş",
            "Program güncellemesi tamamlanmıyor",
            "Microsoft Word açılmıyor"
        };

        string[] hesap =
        {
            "Kullanıcı şifresi unutuldu",
            "Hesap kilitlendi",
            "İki aşamalı doğrulama çalışmıyor",
            "Kurumsal e-posta şifresi değiştirilemiyor"
        };

        string[] yazici =
        {
            "Yazıcı kağıt sıkıştırıyor",
            "Yazıcı soluk çıktı veriyor",
            "Tarayıcı belgeyi bilgisayara aktarmıyor",
            "Yazıcı çevrim dışı görünüyor"
        };

        string[] sorunlar = null;

        if (kategori == "Bilgisayar")
        {
            sorunlar = bilgisayar;
        }
        else if (kategori == "İnternet ve Ağ")
        {
            sorunlar = internet;
        }
        else if (kategori == "Yazılım")
        {
            sorunlar = yazilim;
        }
        else if (kategori == "Hesap ve Güvenlik")
        {
            sorunlar = hesap;
        }
        else if (kategori == "Yazıcı ve Çevre Birimleri")
        {
            sorunlar = yazici;
        }

        Console.WriteLine("\n===== ARIZA TÜRLERİ =====");

        for (int i = 0; i < sorunlar.Length; i++)
        {
            Console.WriteLine((i + 1) + "- " + sorunlar[i]);
        }

        Console.Write("\nArıza türünü seçiniz: ");
        int secim = int.Parse(Console.ReadLine());

        if (secim >= 1 && secim <= sorunlar.Length)
        {
            return sorunlar[secim - 1];
        }
        else
        {
            Console.WriteLine("Geçersiz seçim. İlk arıza türü seçildi.");
            return sorunlar[0];
        }
    }
}

