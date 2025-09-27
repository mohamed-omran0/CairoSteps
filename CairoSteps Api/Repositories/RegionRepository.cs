using AutoMapper;
using CairoSteps_Api.Data;
using CairoSteps_Api.Model.Domain;
using CairoSteps_Api.Model.DTO;

namespace CairoSteps_Api.Repositories
{
    public class RegionRepository : Repository<Region>, IRegionRepository
    {
        private readonly AppDbContext db;
        private readonly IMapper mp;

        public RegionRepository(AppDbContext db,IMapper mp):base(db) 
        {
            this.db = db;
            this.mp = mp;
        }
        public async Task<Region> UpdateByIdAsync(Region region, UpdateRegionDto dto)
        {
            mp.Map(dto, region);
            await db.SaveChangesAsync();
            return region;
        }
    }
}
