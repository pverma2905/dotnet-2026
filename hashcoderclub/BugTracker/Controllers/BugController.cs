using BugTracker.Config;
using BugTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BugTracker.Controllers
{
    public class BugController : Controller
    {
        private readonly BugTrackerContext _dbContext;

        public BugController(BugTrackerContext dbContext)
        {
            this._dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            var bugs = await _dbContext.Bugs.ToListAsync();
            return View(bugs);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(BugModel bug)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            await _dbContext.Bugs.AddAsync(bug);
            await _dbContext.SaveChangesAsync();

            return RedirectToAction("Index");
            
        }


        public async Task <IActionResult> Edit(int id)
        {
            var bug = await _dbContext.Bugs.FindAsync(id);
            return View(bug);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id,BugModel bug)
        {
            if (!ModelState.IsValid)
            {
                return View(bug);
            }

            _dbContext.Bugs.Update(bug);
            await _dbContext.SaveChangesAsync();
            return RedirectToAction("Index");

        }
       
        
        [HttpGet]
        public async Task<IActionResult> DeleteBug(int id)
        {
            var bug = await _dbContext.Bugs.FindAsync(id);
            if (bug == null)
                return NotFound();

            return View("Delete", bug); // 👈 explicit view name
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBug(BugModel model)
        {
            var bug = await _dbContext.Bugs.FindAsync(model.Id);
            if (bug == null)
            {
                return NotFound();
            }

            _dbContext.Bugs.Remove(bug);
            await _dbContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var bug = await _dbContext.Bugs.FindAsync(id);
            if (bug == null)
                return NotFound();

            return View(bug); // 👈 explicit view name
        }

    }
}
