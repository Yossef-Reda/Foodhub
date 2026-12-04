namespace FoodHub.ViewModels;

// بيانات خفيفة للـ menu — مش محتاجين الـ Entity كله
public record CategoryMenuItem(string Name, string Slug, string Icon, int RestaurantCount);
