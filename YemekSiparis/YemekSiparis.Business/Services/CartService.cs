using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Exceptions;

namespace YemekSiparis.Business.Services
{
    public class CartService
    {
        private readonly Dictionary<MenuItem, int> _items = new();

        public int? RestaurantId { get; private set; }
        public IReadOnlyDictionary<MenuItem, int> Items => _items;
        public bool IsEmpty => _items.Count == 0;
        public decimal Toplam => _items.Sum(kv => kv.Key.Fiyat * kv.Value);

        private MenuItem? Bul(int menuItemId) => _items.Keys.FirstOrDefault(k => k.Id == menuItemId);

        public void Add(MenuItem urun, int adet = 1)
        {
            if (adet <= 0) throw new ArgumentException("Adet en az 1 olmalıdır.");
            if (!urun.Stokta) throw new StokYetersizException(urun.Ad);
            if (RestaurantId != null && RestaurantId != urun.RestaurantId) throw new DogrulamaHatasiException("Sepetinizde başka bir restorana ait ürünler var. Önce sepeti boşaltın.");

            var mevcut = Bul(urun.Id);
            if (mevcut != null) _items[mevcut] += adet;
            else _items[urun] = adet;
            RestaurantId = urun.RestaurantId;
        }

        public void Remove(int menuItemId)
        {
            var mevcut = Bul(menuItemId);
            if (mevcut != null) _items.Remove(mevcut);
            if (_items.Count == 0) RestaurantId = null;
        }

        public void SetQuantity (int menuItemId, int adet)
        {
            if(adet <= 0) { Remove(menuItemId); return; }
            var mevcut = Bul(menuItemId) ?? throw new DogrulamaHatasiException("Ürün sepette yok.");
            _items[mevcut] = adet;
        }

        public void Clear()
        {
            _items.Clear();
            RestaurantId = null;
        }
    }
}
