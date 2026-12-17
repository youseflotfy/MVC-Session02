using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Reposities.Contract
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate ,CancellationToken ct =default ); 
    }
}
