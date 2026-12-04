using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YemekSiparis.Domain.Entities
{
    public class Courier : User
    {
        public override string Rol => "Kurye";
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
