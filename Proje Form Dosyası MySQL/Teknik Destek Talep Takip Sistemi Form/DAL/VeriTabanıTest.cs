
using System;
using MySql.Data.MySqlClient;

namespace Teknik_Destek_Talep_Takip_Sistemi_Form.DAL
{
    internal class VeritabaniTest
    {
        public static bool BaglantiyiTestEt()
        {
            try
            {
                using (MySqlConnection baglanti =
                    VeriTabanıBaglanti.BaglantiOlustur())
                {
                    baglanti.Open();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}


