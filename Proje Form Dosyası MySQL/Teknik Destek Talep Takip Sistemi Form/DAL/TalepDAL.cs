
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Teknik_Destek_Talep_Takip_Sistemi_Form.Models;

namespace Teknik_Destek_Talep_Takip_Sistemi_Form.DAL
{
    internal class TalepDAL
    {
        public int TalepEkle(Talep talep)
        {
            using (MySqlConnection baglanti =
                VeriTabanıBaglanti.BaglantiOlustur())
            {
                baglanti.Open();

                string sorgu =
                    "INSERT INTO td_talepler " +
                    "(AdSoyad, UrunKategorisi, Aciklama, Durum) " +
                    "VALUES (@ad, @kategori, @aciklama, @durum)";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@ad", talep.AdSoyad);
                komut.Parameters.AddWithValue("@kategori", talep.UrunKategorisi);
                komut.Parameters.AddWithValue("@aciklama", talep.Aciklama);
                komut.Parameters.AddWithValue("@durum", "Açık");

                komut.ExecuteNonQuery();

                return (int)komut.LastInsertedId;
            }
        }

        public List<Talep> TalepleriGetir()
        {
            List<Talep> talepler = new List<Talep>();

            using (MySqlConnection baglanti =
                VeriTabanıBaglanti.BaglantiOlustur())
            {
                baglanti.Open();

                string sorgu =
                    "SELECT t.TalepNo, t.AdSoyad, t.UrunKategorisi, " +
                    "t.Aciklama, t.Durum, " +
                    "p.PersonelNo, p.AdSoyad AS PersonelAdSoyad, " +
                    "p.UzmanlikAlani, c.CozumAciklamasi " +
                    "FROM td_talepler t " +
                    "LEFT JOIN td_personeller p ON t.PersonelNo = p.PersonelNo " +
                    "LEFT JOIN td_cozum_kayitlari c ON t.TalepNo = c.TalepNo";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                MySqlDataReader okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    Personel personel = null;
                    CozumKaydi cozum = null;

                    if (!okuyucu.IsDBNull(5))
                    {
                        personel = new Personel(
                            okuyucu.GetInt32(5),
                            okuyucu.GetString(6),
                            okuyucu.GetString(7)
                        );
                    }

                    if (!okuyucu.IsDBNull(8) && personel != null)
                    {
                        cozum = new CozumKaydi(
                            okuyucu.GetString(8),
                            personel
                        );
                    }

                    Talep talep = new Talep(
                        okuyucu.GetInt32(0),
                        okuyucu.GetString(1),
                        okuyucu.GetString(2),
                        okuyucu.GetString(3),
                        okuyucu.GetString(4),
                        personel,
                        cozum
                    );

                    talepler.Add(talep);
                }

                okuyucu.Close();
            }

            return talepler;
        }

        public Talep TalepAra(int talepNo)
        {
            List<Talep> talepler = TalepleriGetir();

            foreach (Talep talep in talepler)
            {
                if (talep.TalepNo == talepNo)
                {
                    return talep;
                }
            }

            return null;
        }

        public void TalepSil(int talepNo)
        {
            using (MySqlConnection baglanti =
                VeriTabanıBaglanti.BaglantiOlustur())
            {
                baglanti.Open();

                string sorgu =
                    "DELETE FROM td_talepler WHERE TalepNo = @talepNo";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@talepNo", talepNo);

                komut.ExecuteNonQuery();
            }
        }

        public void TalebiIncelemeyeAl(int talepNo, int personelNo)
        {
            using (MySqlConnection baglanti =
                VeriTabanıBaglanti.BaglantiOlustur())
            {
                baglanti.Open();

                string sorgu =
                    "UPDATE td_talepler SET Durum = @durum, " +
                    "PersonelNo = @personelNo WHERE TalepNo = @talepNo";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@durum", "İnceleniyor");
                komut.Parameters.AddWithValue("@personelNo", personelNo);
                komut.Parameters.AddWithValue("@talepNo", talepNo);

                komut.ExecuteNonQuery();
            }
        }

        public void CozumKaydet(int talepNo, string cozumAciklamasi)
        {
            using (MySqlConnection baglanti =
                VeriTabanıBaglanti.BaglantiOlustur())
            {
                baglanti.Open();

                string sorgu =
                    "UPDATE td_talepler SET Durum = @durum " +
                    "WHERE TalepNo = @talepNo";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@durum", "Çözüldü");
                komut.Parameters.AddWithValue("@talepNo", talepNo);

                komut.ExecuteNonQuery();

                string cozumSorgu =
                    "INSERT INTO td_cozum_kayitlari " +
                    "(TalepNo, CozumAciklamasi) " +
                    "VALUES (@talepNo, @cozum) " +
                    "ON DUPLICATE KEY UPDATE " +
                    "CozumAciklamasi = @cozum";

                MySqlCommand cozumKomut =
                    new MySqlCommand(cozumSorgu, baglanti);

                cozumKomut.Parameters.AddWithValue("@talepNo", talepNo);
                cozumKomut.Parameters.AddWithValue("@cozum", cozumAciklamasi);

                cozumKomut.ExecuteNonQuery();
            }
        }

        public Personel PersonelBul(string kategori)
        {
            using (MySqlConnection baglanti =
                VeriTabanıBaglanti.BaglantiOlustur())
            {
                baglanti.Open();

                string sorgu =
                    "SELECT PersonelNo, AdSoyad, UzmanlikAlani " +
                    "FROM td_personeller " +
                    "WHERE UzmanlikAlani = @kategori";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@kategori", kategori);

                MySqlDataReader okuyucu = komut.ExecuteReader();

                if (okuyucu.Read())
                {
                    Personel personel = new Personel(
                        okuyucu.GetInt32(0),
                        okuyucu.GetString(1),
                        okuyucu.GetString(2)
                    );

                    okuyucu.Close();
                    return personel;
                }

                okuyucu.Close();
                return null;
            }
        }

    }
}

