using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BeFit_Final.Data;
using BeFit_Final.Models;
using Microsoft.AspNetCore.Authorization;

namespace BeFit_Final.Controllers
{
    public class exctypesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public exctypesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: exctypes
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            return View(await _context.exctypes.ToListAsync());
        }

        // GET: exctypes/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exctype = await _context.exctypes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (exctype == null)
            {
                return NotFound();
            }

            return View(exctype);
        }

        // GET: exctypes/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: exctypes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,Name")] exctype exctype)
        {
            if (ModelState.IsValid)
            {
                _context.Add(exctype);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(exctype);
        }

        // GET: exctypes/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exctype = await _context.exctypes.FindAsync(id);
            if (exctype == null)
            {
                return NotFound();
            }
            return View(exctype);
        }

        // POST: exctypes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] exctype exctype)
        {
            if (id != exctype.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(exctype);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!exctypeExists(exctype.Id))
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
            return View(exctype);
        }

        // GET: exctypes/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exctype = await _context.exctypes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (exctype == null)
            {
                return NotFound();
            }

            return View(exctype);
        }

        // POST: exctypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var exctype = await _context.exctypes.FindAsync(id);
            if (exctype != null)
            {
                _context.exctypes.Remove(exctype);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool exctypeExists(int id)
        {
            return _context.exctypes.Any(e => e.Id == id);
        }
    }
}
