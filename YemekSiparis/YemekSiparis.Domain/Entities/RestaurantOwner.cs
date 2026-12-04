using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YemekSiparis.Domain.Entities
{
    public class RestaurantOwner : User
    {
        public override string Rol => "Restorant Sahibi";
        public ICollection<Restaurant> Restaurants { get; set; } = new List<Restaurant>();
    }
}
