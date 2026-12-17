using GymManagementSystem.Contexts;
using GymManagementSystem.Reposities.Contract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepositry _planRepositry;
        private readonly IMemberShipRepository _memberShipRepository;

        //private GymDbContext DbContext = new GymDbContext();
        public PlanController(IPlanRepositry planRepositry,IMemberShipRepository memberShipRepository)
        {
            _planRepositry = planRepositry;
            _memberShipRepository = memberShipRepository;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepositry.GetAllPlans(ct);
            return View(plans);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct) 
        {
            var plan = await _planRepositry.GetPlanById(id, ct);


            if (plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var hasActiveMemberShip = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate >DateTime.Now,ct);
            if (hasActiveMemberShip)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(plan);

        }
    }
}
