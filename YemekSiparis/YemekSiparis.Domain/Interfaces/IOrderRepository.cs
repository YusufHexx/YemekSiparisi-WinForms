using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Entities;

namespace YemekSiparis.Domain.Interfaces
{
    public interface IOrderRepository : IRepository<Order>
    {
        Task<List<Order>> GetByCustomerAsync(int customerId);
        Task<List<Order>> GetByRestaurantAsync(int restaurantId);
        Task<List<Order>> GetByOwnerAsync(int ownerId);
        Task<List<Order>> GetByCourierAsync(int courierId);
    }
}
