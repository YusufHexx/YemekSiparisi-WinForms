using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YemekSiparis.Domain.Entities
{
    public class MenuItem
    {
        private decimal _fiyat;

        public int Id { get; set; }
        public int RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = null!;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public string Ad { get; set; } = string.Empty;
        public string? Aciklama {  get; set; }
        public bool Stokta { get; set; } = true;
        public string? ResimDosyasi { get; set; }

        public decimal Fiyat
        {
            get => _fiyat;
            set
            {
                if (value <= 0) throw new ArgumentException("Fiyat 0'dan büyük olmalıdır.");
                _fiyat = value;
            }
        }
    }
}
