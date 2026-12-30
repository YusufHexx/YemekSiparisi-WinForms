using Microsoft.EntityFrameworkCore;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Interfaces;

namespace YemekSiparis.Data.Repositories
{
    public class ReviewRepository : Repository<Review>, IReviewRepository
    {
        public ReviewRepository(AppDbContext context) : base(context) { }

        public async Task<List<Review>> GetByRestaurantAsync(int restaurantId) => await Set.Include(r => r.Customer).Where(r => r.RestaurantId == restaurantId).OrderByDescending(r => r.Tarih).ToListAsync();

        public async Task<Review?> GetByCustomerAndRestaurantAsync(int customerId, int restaurantId) => await Set.FirstOrDefaultAsync(r => r.CustomerId == customerId && r.RestaurantId == restaurantId);
    }
}
