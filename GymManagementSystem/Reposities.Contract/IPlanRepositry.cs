using GymManagementSystem.Entities;

namespace GymManagementSystem.Reposities.Contract
{
    public interface IPlanRepositry
    {
        Task<IEnumerable<Plan>> GetAllPlans(CancellationToken ct =default);

        Task<Plan?> GetPlanById(int  id,CancellationToken ct =default); 
    }
}
