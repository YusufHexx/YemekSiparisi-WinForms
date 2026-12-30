using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YemekSiparis.Domain.Entities
{
    public class Campaign
    {
        public int Id { get; set; }
        public string Kod { get; set; } = string.Empty;
        public string Etiket { get; set; } = "FIRSAT";
        public string Baslik { get; set; } = string.Empty;
        public string? Aciklama { get; set; }
        public decimal IndirimOrani { get; set; }      
        public decimal MinSepetTutari { get; set; }
        public DateTime? BitisTarihi { get; set; }
        public bool Aktif { get; set; } = true;
        public string RenkBaslangic { get; set; } = "#FF5C00";
        public string RenkBitis { get; set; } = "#FF914D";

        public bool GecerliMi(DateTime simdi) => Aktif && (BitisTarihi == null || BitisTarihi.Value.Date >= simdi.Date);
    }
}
