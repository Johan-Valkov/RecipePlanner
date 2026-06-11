using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RecipePlanner.Data;
using RecipePlanner.Models;
using RecipePlanner.Helpers;

namespace RecipePlanner.Controllers
{
    public class RecipesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public RecipesController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        [AdminOnly]
        public async Task<IActionResult> Index()
        {
            var data = _context.Recipes.Include(r => r.Category);
            return View(await data.ToListAsync());
        }

        // Public browse page (supports optional category filter + search)
        public async Task<IActionResult> Browse(int? categoryId, string? search)
        {
            var query = _context.Recipes
                .Include(r => r.Category)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(r => r.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(r =>
                    r.Name.Contains(term) ||
                    r.RecipeIngredients.Any(ri => ri.Ingredient!.Name.Contains(term))
                );
            }

            ViewData["Categories"] = await _context.Categories.OrderBy(c => c.Id).ToListAsync();
            ViewData["SelectedCategoryId"] = categoryId;
            ViewData["Search"] = search;

            var recipes = await query.OrderByDescending(r => r.Id).ToListAsync();
            return View(recipes);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var recipe = await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (recipe == null) return NotFound();
            return View(recipe);
        }
        [AdminOnly]
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminOnly]
        public async Task<IActionResult> Create(
            [Bind("Id,Name,Description,Instructions,CategoryId")] Recipe recipe,
            IFormFile? imageFile,
            string[]? ingredientNames,
            string[]? ingredientQuantities)
        {
            if (ModelState.IsValid)
            {
                var savedPath = await SaveImageAsync(imageFile);
                if (savedPath != null) recipe.ImagePath = savedPath;

                _context.Add(recipe);
                await _context.SaveChangesAsync();

                await SaveIngredientsAsync(recipe.Id, ingredientNames, ingredientQuantities);

                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", recipe.CategoryId);
            return View(recipe);
        }
        [AdminOnly]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var recipe = await _context.Recipes
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null) return NotFound();

            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", recipe.CategoryId);
            return View(recipe);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        [AdminOnly]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Name,Description,Instructions,CategoryId")] Recipe recipe,
            IFormFile? imageFile,
            string[]? ingredientNames,
            string[]? ingredientQuantities)
        {
            if (id != recipe.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var existing = await _context.Recipes.FindAsync(id);
                    if (existing == null) return NotFound();

                    existing.Name = recipe.Name;
                    existing.Description = recipe.Description;
                    existing.Instructions = recipe.Instructions;
                    existing.CategoryId = recipe.CategoryId;

                    var savedPath = await SaveImageAsync(imageFile);
                    if (savedPath != null) existing.ImagePath = savedPath;

                    await _context.SaveChangesAsync();

                    // Replace ingredient associations
                    var existingLinks = _context.RecipeIngredients.Where(ri => ri.RecipeId == id);
                    _context.RecipeIngredients.RemoveRange(existingLinks);
                    await _context.SaveChangesAsync();

                    await SaveIngredientsAsync(id, ingredientNames, ingredientQuantities);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RecipeExists(recipe.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", recipe.CategoryId);
            return View(recipe);
        }
        [AdminOnly]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var recipe = await _context.Recipes
                .Include(r => r.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (recipe == null) return NotFound();
            return View(recipe);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AdminOnly]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var recipe = await _context.Recipes.FindAsync(id);
            if (recipe != null) _context.Recipes.Remove(recipe);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RecipeExists(int id) => _context.Recipes.Any(e => e.Id == id);

        // ---- Helpers ----

        private async Task<string?> SaveImageAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;

            var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "recipes");
            Directory.CreateDirectory(uploadsDir);

            var safeName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var fullPath = Path.Combine(uploadsDir, safeName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/recipes/{safeName}";
        }

        private async Task SaveIngredientsAsync(int recipeId, string[]? names, string[]? quantities)
        {
            if (names == null) return;

            for (int i = 0; i < names.Length; i++)
            {
                var name = names[i]?.Trim();
                if (string.IsNullOrEmpty(name)) continue;

                var quantity = (quantities != null && i < quantities.Length)
                    ? quantities[i]?.Trim() ?? ""
                    : "";

                // Find existing or create new Ingredient (so we reuse, not duplicate)
                var ingredient = await _context.Ingredients
                    .FirstOrDefaultAsync(x => x.Name == name);

                if (ingredient == null)
                {
                    ingredient = new Ingredient { Name = name };
                    _context.Ingredients.Add(ingredient);
                    await _context.SaveChangesAsync();
                }

                _context.RecipeIngredients.Add(new RecipeIngredient
                {
                    RecipeId = recipeId,
                    IngredientId = ingredient.Id,
                    Quantity = quantity
                });
            }

            await _context.SaveChangesAsync();
        }
    }
}