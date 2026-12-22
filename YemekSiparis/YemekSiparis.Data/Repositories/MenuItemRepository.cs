using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Interfaces;

namespace YemekSiparis.Data.Repositories
{
    public class MenuItemRepository : Repository<MenuItem>, IMenuItemRepository
    {
        public MenuItemRepository(AppDbContext context) : base(context) { }

        public async Task<List<MenuItem>> GetByRestaurantAsync(int restaurantId) => await Set.Include(m => m.Category).Where(m => m.RestaurantId == restaurantId).OrderBy(m => m.Category.Ad).ThenBy(m => m.Ad).ToListAsync();
        public async Task<List<MenuItem>> GetByOwnerAsync(int ownerId) => await Set.Include(m => m.Category).Include(m => m.Restaurant).Where(m => m.Restaurant.OwnerId == ownerId).OrderBy(m => m.Restaurant.Ad).ThenBy(m => m.Category.Ad).ThenBy(m => m.Ad).ToListAsync();
    }
}
