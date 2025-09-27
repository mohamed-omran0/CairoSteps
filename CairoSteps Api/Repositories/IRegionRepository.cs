using CairoSteps_Api.Model.Domain;
using CairoSteps_Api.Model.DTO;

namespace CairoSteps_Api.Repositories
{
    public interface IRegionRepository : IRepository<Region>
    {
        Task<Region> UpdateByIdAsync(Region region,UpdateRegionDto dto);
    }
}
