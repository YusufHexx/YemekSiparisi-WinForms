using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Entities;

namespace YemekSiparis.Domain.Interfaces
{
    public interface IMenuItemRepository : IRepository<MenuItem>
    {
        Task<List<MenuItem>> GetByRestaurantAsync(int restaurantId);
        Task<List<MenuItem>> GetByOwnerAsync(int ownerId);
        Task<List<MenuItem>> GetForSearchAsync(decimal? minFiyat, decimal? maxFiyat, bool sadeceStokta);
        Task<List<MenuItem>> GetBestSellersAsync(int adet);
    }
}
