using FoodHub.Models;
using FoodHub.ViewModels;

namespace FoodHub.Mappers;

public static class ReviewMappers
{
    public static ReviewFormViewModel ToFormViewModel(this Review review) => new()
    {
        Id = review.Id,
        RestaurantId = review.RestaurantId,
        RestaurantName = review.Restaurant?.Name,
        CustomerName = review.CustomerName,
        Rating = review.Rating,
        Comment = review.Comment
    };

    public static void ApplyTo(this ReviewFormViewModel vm, Review review)
    {
        review.CustomerName = vm.CustomerName.Trim();
        review.Rating = vm.Rating;
        review.Comment = string.IsNullOrWhiteSpace(vm.Comment) ? null : vm.Comment.Trim();
    }
}
