using FoodHub.Data;
using FoodHub.Helpers;
using FoodHub.Mappers;
using FoodHub.Models;
using FoodHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Areas.Admin.Controllers;

// S4: نفس CRUD بتاع Session 3 — اتنقل للـ Admin Area
// نفس اسم الـ Controller العام بس namespace + [Area] مختلفين → مفيش تعارض
[Area("Admin")]
public class RestaurantsController : Controller
{
    private readonly AppDbContext _db;

    public RestaurantsController(AppDbContext db)
    {
        _db = db;
    }

    // GET /admin/restaurants
    public async Task<IActionResult> Index()
    {
        var restaurants = await _db.Restaurants
            .AsNoTracking()
            .Include(r => r.Category)
            .Include(r => r.MenuItems)
            .OrderBy(r => r.Name)
            .ToListAsync();

        return View(restaurants);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var vm = new RestaurantFormViewModel();
        await FillCategoriesAsync(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RestaurantFormViewModel vm)
    {
        await ResolveSlugAsync(vm);

        if (!ModelState.IsValid)
        {
            await FillCategoriesAsync(vm);
            return View(vm);
        }

        var restaurant = new Restaurant();
        vm.ApplyTo(restaurant);
        _db.Restaurants.Add(restaurant);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Restaurant '{restaurant.Name}' was created → /r/{restaurant.Slug}";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var restaurant = await _db.Restaurants.FindAsync(id);
        if (restaurant is null)
            return NotFound();

        var vm = restaurant.ToFormViewModel();
        await FillCategoriesAsync(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RestaurantFormViewModel vm)
    {
        if (id != vm.Id)
            return BadRequest();

        await ResolveSlugAsync(vm);

        if (!ModelState.IsValid)
        {
            await FillCategoriesAsync(vm);
            return View(vm);
        }

        var restaurant = await _db.Restaurants.FindAsync(id);
        if (restaurant is null)
            return NotFound();

        vm.ApplyTo(restaurant);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Changes saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var restaurant = await _db.Restaurants
            .AsNoTracking()
            .Include(r => r.Category)
            .Include(r => r.MenuItems)
            .FirstOrDefaultAsync(r => r.Id == id);

        return restaurant is null ? NotFound() : View(restaurant);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var restaurant = await _db.Restaurants.FindAsync(id);
        if (restaurant is null)
            return NotFound();

        _db.Restaurants.Remove(restaurant);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"'{restaurant.Name}' was deleted.";
        return RedirectToAction(nameof(Index));
    }

    // slug فاضي → نولّده من الاسم ونضمن إنه unique (pizza-corner-2 ...)
    // slug مكتوب بإيد الـ Admin → لو مستخدم نرجّع Validation error
    private async Task ResolveSlugAsync(RestaurantFormViewModel vm)
    {
        if (string.IsNullOrWhiteSpace(vm.Slug))
        {
            var baseSlug = SlugHelper.Slugify(vm.Name);
            var slug = baseSlug;
            var i = 2;
            while (await _db.Restaurants.AnyAsync(r => r.Slug == slug && r.Id != vm.Id))
                slug = $"{baseSlug}-{i++}";
            vm.Slug = slug;
        }
        else if (await _db.Restaurants.AnyAsync(r => r.Slug == vm.Slug && r.Id != vm.Id))
        {
            ModelState.AddModelError(nameof(vm.Slug), "This slug is already used by another restaurant.");
        }
    }

    private async Task FillCategoriesAsync(RestaurantFormViewModel vm)
    {
        var categories = await _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        vm.Categories = new SelectList(categories, nameof(Category.Id), nameof(Category.Name), vm.CategoryId);
    }
}
