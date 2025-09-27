using CairoSteps_Api.Model.Domain;
using CairoSteps_Api.Model.DTO;

namespace CairoSteps_Api.Repositories
{
    public interface IWalkRepository:IRepository<Walk>
    {
        Task<Walk> UpdateAsync(UpdateWalkDto dto, Walk walk);
    }
}
