using BeFit_Final.Data;
using BeFit_Final.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace BeFit_Final.Controllers
{
    [Authorize]
    public class excstatsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<applicationUser> _userManager;

        public excstatsController(ApplicationDbContext context, UserManager<applicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: excstats
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var fourWeeksAgo = DateTime.Now.AddDays(-28);

            var stats = await _context.exccombines
                .Include(e => e.ExerciseType)
                .Include(e => e.Session)
                .Where(e => e.UserId == user.Id && e.Session.StartDateTime >= fourWeeksAgo)
                .GroupBy(e => new { e.ExerciseTypeId, e.ExerciseType.Name })
                .Select(g => new excstats
                {
                    excName = g.Key.Name,
                    xTimes = g.Count(),
                    xRepeat = g.Sum(e => e.Reps * e.Sets),
                    avgWeight = g.Average(e => e.Weight),
                    maxWeight = g.Max(e => e.Weight)
                })
                .ToListAsync();

            return View(stats);
        }
    }
}
