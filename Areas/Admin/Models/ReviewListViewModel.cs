using FoodHub.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FoodHub.Areas.Admin.Models;

public class ReviewListViewModel
{
    public List<Review> Reviews { get; set; } = [];
    public IEnumerable<SelectListItem> Restaurants { get; set; } = [];
    public int? RestaurantId { get; set; }
    public int? Rating { get; set; }
    public double Average => Reviews.Count == 0 ? 0 : Math.Round(Reviews.Average(r => r.Rating), 1);
}
