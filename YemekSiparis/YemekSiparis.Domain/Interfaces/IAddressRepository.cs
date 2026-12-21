using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Entities;

namespace YemekSiparis.Domain.Interfaces
{
    public interface IAddressRepository : IRepository<Address>
    {
        Task<List<Address>> GetByCustomerAsync(int customerId);
    }
}
