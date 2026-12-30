using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Interfaces;
using YemekSiparis.Domain.Enums;

namespace YemekSiparis.Data.Repositories
{
    public class MenuItemRepository : Repository<MenuItem>, IMenuItemRepository
    {
        public MenuItemRepository(AppDbContext context) : base(context) { }

        public async Task<List<MenuItem>> GetByRestaurantAsync(int restaurantId) => await Set.Include(m => m.Category).Where(m => m.RestaurantId == restaurantId).OrderBy(m => m.Category.Ad).ThenBy(m => m.Ad).ToListAsync();
        public async Task<List<MenuItem>> GetByOwnerAsync(int ownerId) => await Set.Include(m => m.Category).Include(m => m.Restaurant).Where(m => m.Restaurant.OwnerId == ownerId).OrderBy(m => m.Restaurant.Ad).ThenBy(m => m.Category.Ad).ThenBy(m => m.Ad).ToListAsync();
        public async Task<List<MenuItem>> GetForSearchAsync(decimal? minFiyat, decimal? maxFiyat, bool sadeceStokta)
        {
            var sorgu = Set.Include(m => m.Category).Include(m => m.Restaurant).AsQueryable();
            if (minFiyat != null) sorgu = sorgu.Where(m => m.Fiyat >= minFiyat);
            if (maxFiyat != null) sorgu = sorgu.Where(m => m.Fiyat <= maxFiyat);
            if (sadeceStokta) sorgu = sorgu.Where(m => m.Stokta);
            return await sorgu.ToListAsync();
        }
        public async Task<List<MenuItem>> GetBestSellersAsync(int adet)
        {
            var satislar = await (from i in Context.Set<OrderItem>() join o in Context.Set<Order>() on i.OrderId equals o.Id where o.Durum != OrderStatus.Iptal group i by i.MenuItemId into g select new { MenuItemId = g.Key, Adet = g.Sum(x => x.Adet) }).OrderByDescending(x => x.Adet).Take(adet * 2).ToListAsync();
            var idler = satislar.Select(s => s.MenuItemId).ToList();
            var satilanlar = await Set.Include(m => m.Category).Include(m => m.Restaurant).Where(m => idler.Contains(m.Id) && m.Stokta).ToListAsync();

            var sonuc = satilanlar.OrderByDescending(m => satislar.First(s => s.MenuItemId == m.Id).Adet).Take(adet).ToList();

            if (sonuc.Count < adet)
            {
                var haric = sonuc.Select(m => m.Id).ToList();
                var ek = await Set.Include(m => m.Category).Include(m => m.Restaurant).Where(m => m.Stokta && !haric.Contains(m.Id)).OrderByDescending(m => m.Restaurant.Puan).ThenBy(m => m.Ad).Take(adet - sonuc.Count).ToListAsync();
                sonuc.AddRange(ek);
            }
            return sonuc;
        }
    }
}
