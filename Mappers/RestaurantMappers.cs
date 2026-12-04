using FoodHub.Helpers;
using FoodHub.Models;
using FoodHub.ViewModels;

namespace FoodHub.Mappers;

// Entity ⇄ ViewModel (نفس فكرة StockMappers في FinShark)
public static class RestaurantMappers
{
    // Entity → ViewModel: GET Edit
    public static RestaurantFormViewModel ToFormViewModel(this Restaurant r) => new()
    {
        Id = r.Id,
        Name = r.Name,
        Slug = r.Slug,
        Description = r.Description,
        Address = r.Address,
        Phone = r.Phone,
        DeliveryFee = r.DeliveryFee,
        MinOrder = r.MinOrder,
        DeliveryMinutes = r.DeliveryMinutes,
        IsOpen = r.IsOpen,
        CategoryId = r.CategoryId
    };

    // ViewModel → Entity: الحقول المسموح بيها بس (Id و CreatedAt مش من الفورم)
    public static void ApplyTo(this RestaurantFormViewModel vm, Restaurant r)
    {
        r.Name = vm.Name.Trim();
        // S4: Slug فاضي → نولّده من الاسم
        r.Slug = string.IsNullOrWhiteSpace(vm.Slug) ? SlugHelper.Slugify(vm.Name) : vm.Slug.Trim().ToLowerInvariant();
        r.Description = vm.Description?.Trim();
        r.Address = vm.Address.Trim();
        r.Phone = vm.Phone.Replace(" ", "").Replace("-", "");
        r.DeliveryFee = vm.DeliveryFee;
        r.MinOrder = vm.MinOrder;
        r.DeliveryMinutes = vm.DeliveryMinutes;
        r.IsOpen = vm.IsOpen;
        r.CategoryId = vm.CategoryId;
    }
}
