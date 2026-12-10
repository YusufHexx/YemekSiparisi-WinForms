using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Interfaces;

namespace YemekSiparis.Data.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext Context;
        protected readonly DbSet<T> Set;

        public Repository(AppDbContext context)
        {
            Context = context;
            Set = context.Set<T>();
        }

        public virtual async Task<T?> GetByIdAsync(int id) => await Set.FindAsync(id);
        public virtual async Task<List<T>> GetAllAsync() => await Set.ToListAsync();
        public virtual async Task AddAsync(T entity) => await Set.AddAsync(entity);
        public virtual void Update(T entity) => Set.Update(entity);
        public virtual void Delete(T entity) => Set.Remove(entity);
        public Task<int> SaveChangesAsync() => Context.SaveChangesAsync();
    }
}
