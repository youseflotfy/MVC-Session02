using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Reposities.Contract;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories
{
    public class PlanRepositry : IPlanRepositry
    {
        private readonly GymDbContext _dbContext;

        // private GymDbContext GymDbContext = new GymDbContext();
        public PlanRepositry(GymDbContext dbContext)
        {
           _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllPlans(CancellationToken ct)
        {
            var plans = await _dbContext.Plans.ToListAsync(ct);
            return plans;
        }

        public async Task<Plan?> GetPlanById(int id, CancellationToken ct = default)
        {
           return await _dbContext.Plans.FindAsync([id], ct);
            
        }
    }
}
