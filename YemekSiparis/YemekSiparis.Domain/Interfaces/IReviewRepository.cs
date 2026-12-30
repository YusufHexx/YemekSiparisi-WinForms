using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Entities;

namespace YemekSiparis.Domain.Interfaces
{
    public interface IReviewRepository : IRepository<Review>
    {
        Task<List<Review>> GetByRestaurantAsync(int restaurantId);
        Task<Review?> GetByCustomerAndRestaurantAsync(int customerId, int restaurantId);
    }
}
