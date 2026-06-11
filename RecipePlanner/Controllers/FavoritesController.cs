using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipePlanner.Data;
using RecipePlanner.Helpers;

namespace RecipePlanner.Controllers
{
    public class FavoritesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FavoritesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var ids = HttpContext.Session.GetFavorites();
            var recipes = await _context.Recipes
                .Include(r => r.Category)
                .Where(r => ids.Contains(r.Id))
                .ToListAsync();
            return View(recipes);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int id)
        {
            var ids = HttpContext.Session.GetFavorites();
            if (!ids.Contains(id))
            {
                ids.Add(id);
                HttpContext.Session.SaveFavorites(ids);
            }
            return RedirectBack();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            var ids = HttpContext.Session.GetFavorites();
            ids.Remove(id);
            HttpContext.Session.SaveFavorites(ids);
            return RedirectBack();
        }

        private IActionResult RedirectBack()
        {
            var referer = Request.Headers["Referer"].ToString();
            return string.IsNullOrEmpty(referer)
                ? RedirectToAction(nameof(Index))
                : Redirect(referer);
        }
    }
}