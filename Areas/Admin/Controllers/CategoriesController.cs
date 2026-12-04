using FoodHub.Data;
using FoodHub.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Areas.Admin.Controllers;

// أسايمنت S3/S4: CRUD الأنواع جوه الـ Admin
[Area("Admin")]
public class CategoriesController : Controller
{
    private readonly AppDbContext _db;

    public CategoriesController(AppDbContext db)
    {
        _db = db;
    }

    // GET /admin/categories
    public async Task<IActionResult> Index()
    {
        var categories = await _db.Categories
            .AsNoTracking()
            .Include(c => c.Restaurants)
            .OrderBy(c => c.Name)
            .ToListAsync();

        return View(categories);
    }

    [HttpGet]
    public IActionResult Create() => View(new Category());

    // [Bind] → Whitelist: Name و Slug و Icon بس (Id و Restaurants مش من الفورم)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(nameof(Category.Name), nameof(Category.Slug), nameof(Category.Icon))] Category category)
    {
        category.Slug = category.Slug.Trim().ToLowerInvariant();
        if (await _db.Categories.AnyAsync(c => c.Slug == category.Slug))
            ModelState.AddModelError(nameof(Category.Slug), "This slug is already used.");

        if (!ModelState.IsValid)
            return View(category);

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Category '{category.Name}' was created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        return category is null ? NotFound() : View(category);
    }

    [HttpPost, ActionName("Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPost(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category is null)
            return NotFound();

        // TryUpdateModelAsync → نحدّث 3 حقول بس في الـ Entity الموجود
        if (!await TryUpdateModelAsync(category, prefix: "", c => c.Name, c => c.Slug, c => c.Icon))
            return View(category);

        category.Slug = category.Slug.Trim().ToLowerInvariant();
        if (await _db.Categories.AnyAsync(c => c.Slug == category.Slug && c.Id != id))
        {
            ModelState.AddModelError(nameof(Category.Slug), "This slug is already used.");
            return View(category);
        }

        await _db.SaveChangesAsync();

        TempData["Success"] = "Category saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _db.Categories
            .AsNoTracking()
            .Include(c => c.Restaurants)
            .FirstOrDefaultAsync(c => c.Id == id);

        return category is null ? NotFound() : View(category);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category is null)
            return NotFound();

        // Category → Restaurant = Restrict في الـ DbContext → SQL هيرفض المسح
        // نتأكد بنفسنا ونرجّع رسالة بدل Exception
        if (await _db.Restaurants.AnyAsync(r => r.CategoryId == id))
        {
            TempData["Error"] = $"'{category.Name}' still has restaurants. Move them first.";
            return RedirectToAction(nameof(Index));
        }

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"'{category.Name}' was deleted.";
        return RedirectToAction(nameof(Index));
    }
}
