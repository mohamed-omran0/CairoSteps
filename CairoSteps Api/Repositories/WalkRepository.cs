using AutoMapper;
using CairoSteps_Api.Data;
using CairoSteps_Api.Model.Domain;
using CairoSteps_Api.Model.DTO;
using System.Linq.Expressions;

namespace CairoSteps_Api.Repositories
{
    public class WalkRepository : Repository<Walk>, IWalkRepository
    {
        private readonly AppDbContext db;
        private readonly IMapper mp;

        public WalkRepository(AppDbContext db,IMapper mp):base(db)
        {
            this.db = db;
            this.mp = mp;
        }

        public async Task<Walk> UpdateAsync(UpdateWalkDto dto, Walk walk)
        {
            mp.Map(dto, walk);
            await db.SaveChangesAsync();
            return walk;
        }
    }
}
