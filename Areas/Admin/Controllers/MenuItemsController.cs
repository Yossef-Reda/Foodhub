using FoodHub.Data;
using FoodHub.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Areas.Admin.Controllers;

// S4: CRUD للمنيو — وفيه طريقتين تانيين للـ Model Binding الآمن:
//   Create → [Bind]               (Whitelist على الـ Entity نفسه)
//   Edit   → TryUpdateModelAsync  (نحدّث Entity موجود بحقول محددة بس)
[Area("Admin")]
public class MenuItemsController : Controller
{
    private readonly AppDbContext _db;

    public MenuItemsController(AppDbContext db)
    {
        _db = db;
    }

    // GET /admin/menuitems?restaurantId=2
    public async Task<IActionResult> Index(int? restaurantId)
    {
        var restaurants = await _db.Restaurants.AsNoTracking().OrderBy(r => r.Name).ToListAsync();
        if (restaurants.Count == 0)
            return RedirectToAction("Index", "Restaurants");

        var selectedId = restaurantId ?? restaurants[0].Id;
        var restaurant = await _db.Restaurants
            .AsNoTracking()
            .Include(r => r.MenuItems.OrderBy(m => m.Name))
            .FirstOrDefaultAsync(r => r.Id == selectedId);

        if (restaurant is null)
            return NotFound();

        ViewBag.Restaurants = restaurants;
        return View(restaurant);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int restaurantId)
    {
        var restaurant = await _db.Restaurants.FindAsync(restaurantId);
        if (restaurant is null)
            return NotFound();

        ViewBag.RestaurantName = restaurant.Name;
        return View(new MenuItem { RestaurantId = restaurantId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind(nameof(MenuItem.Name), nameof(MenuItem.Description), nameof(MenuItem.Price),
              nameof(MenuItem.IsAvailable), nameof(MenuItem.IsPopular), nameof(MenuItem.RestaurantId))] MenuItem item)
    {
        var restaurant = await _db.Restaurants.FindAsync(item.RestaurantId);
        if (restaurant is null)
            return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.RestaurantName = restaurant.Name;
            return View(item);
        }

        _db.MenuItems.Add(item);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"'{item.Name}' added to {restaurant.Name}.";
        return RedirectToAction(nameof(Index), new { restaurantId = item.RestaurantId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.MenuItems.Include(m => m.Restaurant).FirstOrDefaultAsync(m => m.Id == id);
        if (item is null)
            return NotFound();

        ViewBag.RestaurantName = item.Restaurant!.Name;
        return View(item);
    }

    // الـ GET والـ POST نفس الـ parameters (int id) → لازم اسم C# مختلف + ActionName
    [HttpPost, ActionName("Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPost(int id)
    {
        var item = await _db.MenuItems.FindAsync(id);
        if (item is null)
            return NotFound();

        // بيقرا من الفورم الحقول دي بس، ويعمل Validation، ويحطها في الـ Entity
        // RestaurantId مش في القائمة → محدش يقدر ينقل الصنف لمطعم تاني من الفورم
        var updated = await TryUpdateModelAsync(item, prefix: "",
            m => m.Name, m => m.Description, m => m.Price, m => m.IsAvailable, m => m.IsPopular);

        if (!updated)
        {
            ViewBag.RestaurantName = (await _db.Restaurants.FindAsync(item.RestaurantId))?.Name;
            return View(item);
        }

        await _db.SaveChangesAsync();

        TempData["Success"] = $"'{item.Name}' updated.";
        return RedirectToAction(nameof(Index), new { restaurantId = item.RestaurantId });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.MenuItems.AsNoTracking().Include(m => m.Restaurant).FirstOrDefaultAsync(m => m.Id == id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _db.MenuItems.FindAsync(id);
        if (item is null)
            return NotFound();

        _db.MenuItems.Remove(item);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"'{item.Name}' deleted.";
        return RedirectToAction(nameof(Index), new { restaurantId = item.RestaurantId });
    }
}
