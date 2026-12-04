using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FoodHub.ViewModels;

public class ReviewFormViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose a restaurant")]
    [Display(Name = "Restaurant")]
    public int RestaurantId { get; set; }

    [Required, StringLength(60)]
    [Display(Name = "Your name")]
    public string CustomerName { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
    public int Rating { get; set; } = 5;

    [StringLength(500)]
    [DataType(DataType.MultilineText)]
    public string? Comment { get; set; }

    [ValidateNever]
    public string? RestaurantName { get; set; }

    [ValidateNever]
    public IEnumerable<SelectListItem> Restaurants { get; set; } = [];
}
