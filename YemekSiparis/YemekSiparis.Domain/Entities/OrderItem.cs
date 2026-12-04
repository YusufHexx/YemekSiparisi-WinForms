using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YemekSiparis.Domain.Entities
{
    public class OrderItem
    {
        public int Id { get; private set; }
        public int OrderId { get; private set; }
        public int MenuItemId { get; private set; }
        public MenuItem MenuItem { get; private set; } = null!;
        public int Adet { get; private set; }
        public decimal BirimFiyat { get; private set; }
        public decimal AraToplam => Adet * BirimFiyat;

        private OrderItem() { } //EF Core için

        public OrderItem(MenuItem menuItem, int adet)
        {
            MenuItem = menuItem;
            MenuItemId = menuItem.Id;
            Adet = adet;
            BirimFiyat = menuItem.Fiyat;
        }

        public void AdetArtir(int miktar) => Adet += miktar;
    }
}
