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
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context) { }

        public async Task<User?> GetByEmailAsync(string email) => await Set.FirstOrDefaultAsync(u => u.Email == email.Trim().ToLowerInvariant());
        public async Task<List<Courier>> GetCouriersAsync() => await Context.Set<Courier>().OrderBy(c => c.Ad).ToListAsync();
    }
}
