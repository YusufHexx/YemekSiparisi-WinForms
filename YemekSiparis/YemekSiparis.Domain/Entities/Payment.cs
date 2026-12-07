using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Enums;

namespace YemekSiparis.Domain.Entities
{
    public class Payment
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;
        public decimal Tutar { get; set; }
        public PaymentType Tip { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Now;
    }
}
