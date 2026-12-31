using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Enums;
using YemekSiparis.Domain.Exceptions;

namespace YemekSiparis.Domain.Entities
{
    public class Order
    {
        private readonly List<OrderItem> _items = new List<OrderItem>();

        public int Id { get; private set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
        public int RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = null!;
        public int? CourierId { get; set; }
        public Courier? Courier { get; set; }
        public int AddressId { get; set; }
        public Address Address { get; set; } = null;

        public DateTime Tarih { get; private set; } = DateTime.Now;
        public OrderStatus Durum { get; private set; } = OrderStatus.Alindi;
        public decimal IndirimTutari { get; private set; }
        public string? IndirimAciklama { get; private set; }
        public decimal OdenecekTutar => ToplamTutar - IndirimTutari;

        public void IndirimUygula(string ad, decimal indirimTutari)
        {
            if (indirimTutari < 0 || indirimTutari > ToplamTutar) throw new ArgumentException("İndirim tutarı geçersiz.");
            IndirimTutari = indirimTutari;
            IndirimAciklama = ad;
        }

        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
        public decimal ToplamTutar => _items.Sum(i => i.AraToplam);

        public void AddItem(MenuItem menuItem, int adet)
        {
            if (Durum != OrderStatus.Alindi)
                throw new InvalidOperationException("Sadece yeni siparişe ürün eklenebilir.");
            if (adet <= 0)
                throw new ArgumentException("Adet en az 1 olmalı!");
            if (!menuItem.Stokta)
                throw new StokYetersizException(menuItem.Ad);

            var mevcut = _items.FirstOrDefault(i => i.MenuItemId == menuItem.Id);
            if (mevcut != null) mevcut.AdetArtir(adet);
            else _items.Add(new OrderItem(menuItem, adet));
        }

        public void ChangeStatus(OrderStatus yeni)
        {
            bool gecerli = (Durum, yeni) switch
            {
                (OrderStatus.Alindi, OrderStatus.Hazirlaniyor) => true,
                (OrderStatus.Hazirlaniyor, OrderStatus.Yolda) => true,
                (OrderStatus.Yolda, OrderStatus.TeslimEdildi) => true,
                (OrderStatus.Alindi or OrderStatus.Hazirlaniyor, OrderStatus.Iptal) => true,
                _ => false
            };

            if(!gecerli) throw new GecersizDurumGecisiException(Durum.ToString(), yeni.ToString());

            Durum = yeni;
        }
    }

}
