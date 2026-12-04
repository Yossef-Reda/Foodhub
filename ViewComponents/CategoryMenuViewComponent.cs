using FoodHub.Data;
using FoodHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.ViewComponents;

// View Component = Partial View + منطق خاص بيه (بيجيب الداتا بنفسه)
// الاسم: CategoryMenu + ViewComponent → بنستدعيه بـ "CategoryMenu"
public class CategoryMenuViewComponent : ViewComponent
{
    private readonly AppDbContext _db;

    public CategoryMenuViewComponent(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var items = await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryMenuItem(c.Name, c.Slug, c.Icon, c.Restaurants.Count))   // Projection → SQL فيه COUNT بس
            .ToListAsync();

        return View(items);   // → Views/Shared/Components/CategoryMenu/Default.cshtml (Convention إجباري)
    }
}
