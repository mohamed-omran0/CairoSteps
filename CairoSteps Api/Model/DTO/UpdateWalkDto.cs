using CairoSteps_Api.Model.Domain;
using System.ComponentModel.DataAnnotations.Schema;

namespace CairoSteps_Api.Model.DTO
{
    public class UpdateWalkDto
    {
      
        public string Name { get; set; }
        public string Description { get; set; }
        public double LengthInKm { get; set; }
        public string? WalkImageUrl { get; set; }


        public Guid DifficultyId { get; set; }
        public Guid RegionId { get; set; }


    }
}
