using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YemekSiparis.Domain.Entities
{
    public class Review
    {
        public int Id { get; set; }
        public int RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = null!;
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
        public int Puan { get; set; }
        public string? Yorum { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Now;
    }
}
