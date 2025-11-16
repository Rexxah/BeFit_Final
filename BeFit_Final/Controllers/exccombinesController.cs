using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BeFit_Final.Data;
using BeFit_Final.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using BeFit_Final.Dtos;

namespace BeFit_Final.Controllers
{
    [Authorize]
    public class exccombinesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<applicationUser> _userManager;

        public exccombinesController(ApplicationDbContext context, UserManager<applicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: exccombines
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var applicationDbContext = _context.exccombines
                .Where(e => e.UserId == user.Id)
                .Include(e => e.ExerciseType)
                .Include(e => e.Session);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: exccombines/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var exccombine = await _context.exccombines
                .Include(e => e.ExerciseType)
                .Include(e => e.Session)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (exccombine == null || exccombine.UserId != user.Id)
            {
                return NotFound();
            }

            return View(exccombine);
        }

        // GET: exccombines/Create
        public async Task<IActionResult> Create()
        {
            var user = await _userManager.GetUserAsync(User);
            
            ViewData["ExerciseTypeId"] = new SelectList(_context.exctypes, "Id", "Name");

            var sessions = _context.excsessions
                .Where(s => s.UserId == user.Id)
                .Select(s => new
                {
                    s.Id,
                    DisplayText = s.StartDateTime.ToString("dd.MM.yyyy HH:mm") + " - " + s.EndDateTime.ToString("dd.MM.yyyy HH:mm")
                })
                .ToList();
            ViewData["SessionId"] = new SelectList(sessions, "Id", "DisplayText");

            return View();
        }


        // POST: exccombines/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(excCombineCreateDto dto)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                var combine = new exccombine
                {
                    SessionId = dto.SessionId,
                    ExerciseTypeId = dto.ExerciseTypeId,
                    Weight = dto.Weight,
                    Sets = dto.Sets,
                    Reps = dto.Reps,
                    UserId = user.Id
                };
                _context.Add(combine);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var userAgain = await _userManager.GetUserAsync(User);

            ViewData["ExerciseTypeId"] = new SelectList(_context.exctypes, "Id", "Name", dto.ExerciseTypeId);
            var sessions = _context.excsessions
                .Where(s => s.UserId == userAgain.Id)
                .Select(s => new
                {
                    s.Id,
                    DisplayText = s.StartDateTime.ToString("dd.MM.yyyy HH:mm") + " - " + s.EndDateTime.ToString("dd.MM.yyyy HH:mm")
                })
                .ToList();
            ViewData["SessionId"] = new SelectList(sessions, "Id", "DisplayText", dto.SessionId);

            return View(dto);
        }



        // GET: exccombines/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var exccombine = await _context.exccombines.FindAsync(id);
            if (exccombine == null || exccombine.UserId != user.Id)
            {
                return NotFound();
            }
            var sessions = _context.excsessions
                .Where(s => s.UserId == user.Id)
                .Select(s => new
                {
                    s.Id,
                    DisplayText = s.StartDateTime.ToString("dd.MM.yyyy HH:mm") + " - " + s.EndDateTime.ToString("dd.MM.yyyy HH:mm")
                })
                .ToList();
            ViewData["SessionId"] = new SelectList(sessions, "Id", "DisplayText", exccombine.SessionId);
            ViewData["ExerciseTypeId"] = new SelectList(_context.exctypes, "Id", "Name", exccombine.ExerciseTypeId);
            return View(exccombine);
        }

        // POST: exccombines/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,SessionId,ExerciseTypeId,Weight,Sets,Reps")] exccombine exccombine)
        {
            if (id != exccombine.Id)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var existingCombine = await _context.exccombines.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
            if (existingCombine == null || existingCombine.UserId != user.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    exccombine.UserId = user.Id;
                    _context.Update(exccombine);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!exccombineExists(exccombine.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            var sessions = _context.excsessions
                .Where(s => s.UserId == user.Id)
                .Select(s => new
                {
                    s.Id,
                    DisplayText = s.StartDateTime.ToString("dd.MM.yyyy HH:mm") + " - " + s.EndDateTime.ToString("dd.MM.yyyy HH:mm")
                })
                .ToList();
            ViewData["SessionId"] = new SelectList(sessions, "Id", "DisplayText", exccombine.SessionId);
            ViewData["ExerciseTypeId"] = new SelectList(_context.exctypes, "Id", "Name", exccombine.ExerciseTypeId);
            return View(exccombine);
        }

        // GET: exccombines/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var exccombine = await _context.exccombines
                .Include(e => e.ExerciseType)
                .Include(e => e.Session)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (exccombine == null || exccombine.UserId != user.Id)
            {
                return NotFound();
            }

            return View(exccombine);
        }

        // POST: exccombines/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var exccombine = await _context.exccombines.FindAsync(id);
            if (exccombine != null && exccombine.UserId == user.Id)
            {
                _context.exccombines.Remove(exccombine);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool exccombineExists(int id)
        {
            return _context.exccombines.Any(e => e.Id == id);
        }
    }
}
