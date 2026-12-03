using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace YemekSiparis.Domain.Entities
{
    public abstract class User
    {
        private string _ad = string.Empty;

        public int Id { get; protected set; }

        public string Ad
        {
            get => _ad;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Ad boş olamaz");
                _ad = value.Trim();
                
            }
        }

        public string Email { get; set; } = string.Empty;
        public string ParolaHash { get; set; } = string.Empty;

        public abstract string Rol { get; }
    }

    public class Customer : User
    {
        public override string Rol => "Müşteri";
        public ICollection<Address> Addresses { get; set; } = new List<Address>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }

    public class Courier : User
    {
        public override string Rol => "Restoran Sahibi";
        public ICollection<Restaurant> Restaurants { get; set; } = new List<Restaurant>();
    }

    public class Admin : User
    {
        public override string Rol => "Yönetici";
    }
}
