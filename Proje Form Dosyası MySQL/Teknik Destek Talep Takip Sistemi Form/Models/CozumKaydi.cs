using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teknik_Destek_Talep_Takip_Sistemi_Form.Models
{
    class CozumKaydi
    {
        public string CozumAciklamasi { get; set; }
        public Personel CozenPersonel { get; set; }

        public CozumKaydi(string cozumAciklamasi, Personel cozenPersonel)
        {
            CozumAciklamasi = cozumAciklamasi;
            CozenPersonel = cozenPersonel;
        }
    }
}
