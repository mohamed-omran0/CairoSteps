using CairoSteps_Api.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CairoSteps_Api.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly AppDbContext db;

        public Repository(AppDbContext db)
        {
            this.db = db;
        }
        public async Task<T> CreateAsync(T entity)
        {
            await db.Set<T>().AddAsync(entity);
            await db.SaveChangesAsync();
            return entity;
        }

        public async Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null, bool Tracked = false,int pageNumber = 1,int  pageSize = 10)
        {
            var entity = db.Set<T>().AsQueryable();

            if (!Tracked)
            {
                entity = entity.AsNoTracking();
            }
            if (filter != null)
            {
                entity = entity.Where(filter);
            }
            entity = entity.Skip(pageSize * (pageNumber - 1)).Take(pageSize);
            return await entity.ToListAsync();
        }

        public async Task<T> GetOneAsync(Expression<Func<T, bool>>? filter = null, bool Tracked = false)
        {
            var regions = db.Set<T>().AsQueryable();
            if (!Tracked)
            {
                regions = regions.AsNoTracking();
            }
            if (filter != null)
            {
                regions = regions.Where(filter);
            }
            return await regions.FirstOrDefaultAsync();
        }

        public async Task<T> DeleteAsync(T entity)
        {
            db.Set<T>().Remove(entity);
            await db.SaveChangesAsync();
            return entity;
        }
    }
}
