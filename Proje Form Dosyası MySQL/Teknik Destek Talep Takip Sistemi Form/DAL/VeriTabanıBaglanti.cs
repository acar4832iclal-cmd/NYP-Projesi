
using MySql.Data.MySqlClient;

namespace Teknik_Destek_Talep_Takip_Sistemi_Form.DAL
{
    internal class VeriTabanıBaglanti
    {
        private static string baglantiAdresi = "";

        public static void BaglantiBilgileriniAyarla(
            string sunucu,
            string port,
            string veritabani,
            string kullanici,
            string sifre)
        {
            baglantiAdresi =
                "Server=" + sunucu + ";" +
                "Port=" + port + ";" +
                "Database=" + veritabani + ";" +
                "Uid=" + kullanici + ";" +
                "Pwd=" + sifre + ";";
        }

        public static MySqlConnection BaglantiOlustur()
        {
            return new MySqlConnection(baglantiAdresi);
        }
    }
}



