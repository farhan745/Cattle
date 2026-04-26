using CattleFarm.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CattleFarm.Controllers
{
    public class CattleController : Controller
    {
        private readonly CattleFarmDbContext _context;

        public CattleController(CattleFarmDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var cattles = await _context.Cattles.ToListAsync();
            return View(cattles);
        }

        public async Task<IActionResult> Details(int id)
        {
            var cattle = await _context.Cattles.FindAsync(id);
            if (cattle == null) return NotFound();
            return View(cattle);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Cattle cattle)
        {
            if (ModelState.IsValid)
            {
                _context.Cattles.Add(cattle);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cattle);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var cattle = await _context.Cattles.FindAsync(id);
            if (cattle == null) return NotFound();
            return View(cattle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Cattle cattle)
        {
            if (id != cattle.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Cattles.Update(cattle);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cattle);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var cattle = await _context.Cattles.FindAsync(id);
            if (cattle == null) return NotFound();
            return View(cattle);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cattle = await _context.Cattles.FindAsync(id);
            if (cattle != null)
            {
                _context.Cattles.Remove(cattle);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}