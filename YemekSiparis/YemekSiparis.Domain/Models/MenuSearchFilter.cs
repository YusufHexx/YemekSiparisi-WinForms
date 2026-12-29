using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YemekSiparis.Domain.Models
{
    public class MenuSearchFilter
    {
        public decimal? MinFiyat {  get; set; }
        public decimal? MaxFiyat { get; set; }
        public List<string> AnahtarKelimeler { get; set; } = new();
        public string? Kategori { get; set; }
        public bool SadeceStokta { get; set; }

        public string Ozet()
        {
            var parcalar = new List<string>();
            if (AnahtarKelimeler.Count > 0) parcalar.Add("Kelimeler: " + string.Join(", ", AnahtarKelimeler));
            if (!string.IsNullOrWhiteSpace(Kategori)) parcalar.Add("Kategori: " + Kategori);
            if (MinFiyat != null) parcalar.Add($"En az {MinFiyat:N0} ₺");
            if (MaxFiyat != null) parcalar.Add($"En çok {MaxFiyat:N0} ₺");
            if (SadeceStokta) parcalar.Add("Sadece stokta olanlar");
            return parcalar.Count == 0 ? "Filtre yok" : string.Join("  |  ", parcalar);
        }
    }
}
