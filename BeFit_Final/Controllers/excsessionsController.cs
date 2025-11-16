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
    public class excsessionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<applicationUser> _userManager;

        public excsessionsController(ApplicationDbContext context, UserManager<applicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: excsessions
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var sessions = await _context.excsessions
                .Where(s => s.UserId == user.Id)
                .ToListAsync();
            return View(sessions);
        }

        // GET: excsessions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var excsession = await _context.excsessions
                .FirstOrDefaultAsync(m => m.Id == id);
            if (excsession == null || excsession.UserId != user.Id)
            {
                return NotFound();
            }

            return View(excsession);
        }

        // GET: excsessions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: excsessions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(excSessionCreateDto dto)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                var session = new excsession
                {
                    StartDateTime = dto.StartDateTime,
                    EndDateTime = dto.EndDateTime,
                    UserId = user.Id
                };
                _context.Add(session);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(dto);
        }


        // GET: excsessions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var excsession = await _context.excsessions.FindAsync(id);
            if (excsession == null || excsession.UserId != user.Id)
            {
                return NotFound();
            }
            return View(excsession);
        }

        // POST: excsessions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StartDateTime,EndDateTime")] excsession excsession)
        {
            if (id != excsession.Id)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var existingSession = await _context.excsessions.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
            if (existingSession == null || existingSession.UserId != user.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    excsession.UserId = user.Id;
                    _context.Update(excsession);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!excsessionExists(excsession.Id))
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
            return View(excsession);
        }

        // GET: excsessions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var excsession = await _context.excsessions
                .FirstOrDefaultAsync(m => m.Id == id);
            if (excsession == null || excsession.UserId != user.Id)
            {
                return NotFound();
            }

            return View(excsession);
        }

        // POST: excsessions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var excsession = await _context.excsessions.FindAsync(id);
            if (excsession != null && excsession.UserId == user.Id)
            {
                _context.excsessions.Remove(excsession);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool excsessionExists(int id)
        {
            return _context.excsessions.Any(e => e.Id == id);
        }
    }
}
