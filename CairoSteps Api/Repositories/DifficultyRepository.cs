using CairoSteps_Api.Data;
using CairoSteps_Api.Model.Domain;

namespace CairoSteps_Api.Repositories
{
    public class DifficultyRepository:Repository<Difficulty>,IDifficultyRepository
    {
        public DifficultyRepository(AppDbContext db):base(db) 
        {
            
        }
    }
}
