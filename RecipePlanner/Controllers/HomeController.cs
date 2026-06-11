using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipePlanner.Data;
using RecipePlanner.Models.ViewModels;
using System.Diagnostics;
using RecipePlanner.Models;

namespace RecipePlanner.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new HomeIndexViewModel
            {
                Categories = await _context.Categories
                    .OrderBy(c => c.Id)
                    .ToListAsync(),
                LatestRecipes = await _context.Recipes
                    .Include(r => r.Category)
                    .OrderByDescending(r => r.Id)
                    .Take(6)
                    .ToListAsync()
            };
            return View(vm);
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View("Error");
    }
}