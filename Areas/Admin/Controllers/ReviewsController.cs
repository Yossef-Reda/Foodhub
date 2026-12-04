using FoodHub.Areas.Admin.Models;
using FoodHub.Data;
using FoodHub.Mappers;
using FoodHub.Models;
using FoodHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Areas.Admin.Controllers;

[Area("Admin")]
public class ReviewsController : Controller
{
    private readonly AppDbContext _db;

    public ReviewsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(int? restaurantId, int? rating)
    {
        var query = _db.Reviews.AsNoTracking().Include(r => r.Restaurant).AsQueryable();

        if (restaurantId is > 0)
            query = query.Where(r => r.RestaurantId == restaurantId);

        if (rating is >= 1 and <= 5)
            query = query.Where(r => r.Rating == rating);

        var vm = new ReviewListViewModel
        {
            Reviews = await query.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id).ToListAsync(),
            Restaurants = await RestaurantOptionsAsync(restaurantId),
            RestaurantId = restaurantId,
            Rating = rating
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? restaurantId)
    {
        var vm = new ReviewFormViewModel { RestaurantId = restaurantId ?? 0 };
        vm.Restaurants = await RestaurantOptionsAsync(vm.RestaurantId);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReviewFormViewModel vm)
    {
        if (vm.RestaurantId > 0 && !await _db.Restaurants.AnyAsync(r => r.Id == vm.RestaurantId))
            ModelState.AddModelError(nameof(vm.RestaurantId), "This restaurant no longer exists.");

        if (!ModelState.IsValid)
        {
            vm.Restaurants = await RestaurantOptionsAsync(vm.RestaurantId);
            return View(vm);
        }

        var review = new Review { RestaurantId = vm.RestaurantId, CreatedAt = DateTime.UtcNow };
        vm.ApplyTo(review);
        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Review added.";
        return RedirectToAction(nameof(Index), new { restaurantId = review.RestaurantId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var review = await _db.Reviews.AsNoTracking().Include(r => r.Restaurant).FirstOrDefaultAsync(r => r.Id == id);
        return review is null ? NotFound() : View(review.ToFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ReviewFormViewModel vm)
    {
        if (id != vm.Id)
            return BadRequest();

        var review = await _db.Reviews.Include(r => r.Restaurant).FirstOrDefaultAsync(r => r.Id == id);
        if (review is null)
            return NotFound();

        ModelState.Remove(nameof(vm.RestaurantId));

        if (!ModelState.IsValid)
        {
            vm.RestaurantId = review.RestaurantId;
            vm.RestaurantName = review.Restaurant?.Name;
            return View(vm);
        }

        vm.ApplyTo(review);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Review saved.";
        return RedirectToAction(nameof(Index), new { restaurantId = review.RestaurantId });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var review = await _db.Reviews.AsNoTracking().Include(r => r.Restaurant).FirstOrDefaultAsync(r => r.Id == id);
        return review is null ? NotFound() : View(review);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var review = await _db.Reviews.FindAsync(id);
        if (review is null)
            return NotFound();

        _db.Reviews.Remove(review);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Review deleted.";
        return RedirectToAction(nameof(Index), new { restaurantId = review.RestaurantId });
    }

    private async Task<IEnumerable<SelectListItem>> RestaurantOptionsAsync(int? selectedId)
    {
        var restaurants = await _db.Restaurants.AsNoTracking().OrderBy(r => r.Name).ToListAsync();
        return new SelectList(restaurants, nameof(Restaurant.Id), nameof(Restaurant.Name), selectedId);
    }
}
