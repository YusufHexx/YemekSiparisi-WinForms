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
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        public OrderRepository(AppDbContext context) : base(context) { }

        private IQueryable<Order> WithDetails() => Set.Include(o => o.Items).ThenInclude(i => i.MenuItem).Include(o => o.Customer).Include(o => o.Restaurant).Include(o => o.Courier).Include(o => o.Address);

        public override async Task<Order?> GetByIdAsync(int id) => await WithDetails().FirstOrDefaultAsync(o => o.Id == id);
        public override async Task<List<Order>> GetAllAsync() => await WithDetails().OrderByDescending(o => o.Tarih).ToListAsync();
        public async Task<List<Order>> GetByCustomerAsync(int customerId) => await WithDetails().Where(o => o.CustomerId == customerId).OrderByDescending(o => o.Tarih).ToListAsync();
        public async Task<List<Order>> GetByRestaurantAsync(int restaurantId) => await WithDetails().Where(o => o.RestaurantId == restaurantId).OrderByDescending(o => o.Tarih).ToListAsync();
        public async Task<List<Order>> GetByOwnerAsync(int ownerId) => await WithDetails().Where(o => o.Restaurant.OwnerId == ownerId).OrderByDescending(o => o.Tarih).ToListAsync();
        public async Task<List<Order>> GetByCourierAsync(int courierId) =>await WithDetails().Where(o => o.CourierId == courierId).OrderByDescending(o => o.Tarih).ToListAsync();

    }
}
