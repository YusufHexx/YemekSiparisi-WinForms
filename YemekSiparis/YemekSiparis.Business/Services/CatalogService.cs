using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Interfaces;

namespace YemekSiparis.Business.Services
{
    public class CatalogService
    {
        private readonly IRepository<Restaurant> _restaurants;
        private readonly IMenuItemRepository _menu;

        public CatalogService(IRepository<Restaurant> restaurants, IMenuItemRepository menu)
        {
            _restaurants = restaurants;
            _menu = menu;
        }

        public Task<List<Restaurant>> GetRestaurantsAsync() => _restaurants.GetAllAsync();
        public Task<List<MenuItem>> GetMenuAsync(int restaurantId) => _menu.GetByRestaurantAsync(restaurantId);
        public Task<List<MenuItem>> GetBestSellersAsync(int adet) => _menu.GetBestSellersAsync(adet);
    }
}
