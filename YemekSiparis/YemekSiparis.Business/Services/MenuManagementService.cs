using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Exceptions;
using YemekSiparis.Domain.Interfaces;

namespace YemekSiparis.Business.Services
{
    public class MenuManagementService
    {
        private readonly IMenuItemRepository _menu;
        private readonly IRepository<Restaurant> _restaurants;
        private readonly IRepository<Category> _categories;

        public MenuManagementService(IMenuItemRepository menu, IRepository<Restaurant> restaurants, IRepository<Category> categories)
        {
            _menu = menu;
            _restaurants = restaurants;
            _categories = categories;
        }

        public Task<List<MenuItem>> GetByOwnerAsync(int ownerId) => _menu.GetByOwnerAsync(ownerId);
        public Task<List<Category>> GetCaregoriesAsync() => _categories.GetAllAsync();

        public async Task<List<Restaurant>> GetOwnerRestaurantsAsync(int ownerId) => (await _restaurants.GetAllAsync()).Where(r => r.OwnerId == ownerId).ToList();

        private static void Dogrula(string ad, decimal fiyat)
        {
            if (string.IsNullOrWhiteSpace(ad)) throw new DogrulamaHatasiException("Ürün adı boş olamaz.");
            if (fiyat <= 0) throw new DogrulamaHatasiException("Fiyat 0'dan büyük olmalıdır.");
        }

        private async Task<Restaurant> SahipRestoraniAsync(int ownerId, int restaurantId)
        {
            var restoran = await _restaurants.GetByIdAsync(restaurantId);
            if (restoran == null || restoran.OwnerId != ownerId) throw new UnauthorizedAccessException("Bu restoran üzerinde yetkiniz yok.");
            return restoran;
        }

        public async Task<MenuItem> AddAsync(int ownerId, int restaurantId, int categoryId, string ad, decimal fiyat, string? aciklama, bool stokta)
        {
            await SahipRestoraniAsync(ownerId, restaurantId);
            Dogrula(ad, fiyat);
            if (await _categories.GetByIdAsync(categoryId) == null) throw new DogrulamaHatasiException("Geçerli bir kategori seçin");

            var urun = new MenuItem
            {
                RestaurantId = restaurantId,
                CategoryId = categoryId,
                Ad = ad.Trim(),
                Fiyat = fiyat,
                Aciklama = aciklama?.Trim(),
                Stokta = stokta
            };
            await _menu.AddAsync(urun);
            await _menu.SaveChangesAsync();
            return urun;
        }

        public async Task UpdateAsync(int ownerId, int menuItemId, int categoryId, string ad, decimal fiyat, string? aciklama, bool stokta)
        {
            var urun = await _menu.GetByIdAsync(menuItemId) ?? throw new DogrulamaHatasiException("Ürün bulunamadı.");
            await SahipRestoraniAsync(ownerId, urun.RestaurantId);
            Dogrula(ad, fiyat);
            if (await _categories.GetByIdAsync(categoryId) == null) throw new DogrulamaHatasiException("Geçerli bir kategori seçin.");

            urun.CategoryId = categoryId;
            urun.Ad = ad.Trim();
            urun.Fiyat = fiyat;
            urun.Aciklama = aciklama?.Trim();
            urun.Stokta = stokta;
            await _menu.SaveChangesAsync();
        }

        public async Task DeleteAsync(int ownerId, int menuItemId)
        {
            var urun = await _menu.GetByIdAsync(menuItemId) ?? throw new DogrulamaHatasiException("Ürün bulunamadı.");
            await SahipRestoraniAsync(ownerId, urun.RestaurantId);

            try
            {
                _menu.Delete(urun);
                await _menu.SaveChangesAsync();
            }
            catch(DbUpdateException)
            {
                throw new DogrulamaHatasiException("Bu ürün geçmiş siparişlerde kullanıldığı için silinemez. Bunun yerine 'Stokta' işaretini kaldırın. ");
            }
        }
    }
}
