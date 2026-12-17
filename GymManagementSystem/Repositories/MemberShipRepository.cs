using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Reposities.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberShipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default)
        {
            return _dbContext.MemberShips.AnyAsync(predicate, ct);
        }
    }
}
