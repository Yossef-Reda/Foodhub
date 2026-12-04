using FoodHub.Data;
using FoodHub.Mappers;
using FoodHub.Models;
using FoodHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Controllers;

public class RestaurantsController : Controller
{
    private readonly AppDbContext _db;

    public RestaurantsController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? category, string? q)
    {
        var query = _db.Restaurants
            .AsNoTracking()
            .Include(r => r.Category)
            .Include(r => r.Reviews)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(r => r.Category!.Slug == category);

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(r => r.Name.Contains(q) || (r.Description != null && r.Description.Contains(q)));

        var restaurants = await query
            .OrderByDescending(r => r.IsOpen)
            .ThenBy(r => r.Name)
            .ToListAsync();

        ViewBag.Categories = await _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        ViewData["CurrentCategory"] = category;
        ViewData["Search"] = q;

        return View(restaurants);
    }

    public async Task<IActionResult> Details(string slug)
    {
        var restaurant = await LoadDetailsAsync(slug);
        return restaurant is null ? NotFound() : View(restaurant);
    }

    [HttpPost("r/{slug:regex(^[[a-z0-9-]]+$)}/reviews")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(string slug, ReviewFormViewModel form)
    {
        var restaurant = await LoadDetailsAsync(slug);
        if (restaurant is null)
            return NotFound();

        form.RestaurantId = restaurant.Id;
        ModelState.Remove(nameof(form.RestaurantId));

        if (!ModelState.IsValid)
        {
            ViewData["ReviewForm"] = form;
            return View(nameof(Details), restaurant);
        }

        var review = new Review { RestaurantId = restaurant.Id, CreatedAt = DateTime.UtcNow };
        form.ApplyTo(review);
        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Thanks! Your review was added.";
        return RedirectToAction(nameof(Details), new { slug });
    }

    private Task<Restaurant?> LoadDetailsAsync(string slug) =>
        _db.Restaurants
            .AsNoTracking()
            .Include(r => r.Category)
            .Include(r => r.MenuItems.Where(m => m.IsAvailable).OrderByDescending(m => m.IsPopular).ThenBy(m => m.Name))
            .Include(r => r.Reviews.OrderByDescending(rv => rv.CreatedAt))
            .FirstOrDefaultAsync(r => r.Slug == slug);
}