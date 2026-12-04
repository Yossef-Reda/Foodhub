using System.Text.RegularExpressions;

namespace FoodHub.Helpers;

// "Pizza Corner!" → "pizza-corner"
public static partial class SlugHelper
{
    // أي حاجة مش حرف لاتيني صغير أو رقم → هتتبدل بشَرطة
    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlphanumeric();

    public static string Slugify(string text)
    {
        var slug = NonAlphanumeric().Replace(text.Trim().ToLowerInvariant(), "-").Trim('-');

        // اسم عربي بالكامل → مفيش حروف لاتيني → slug عشوائي قصير (8 حروف)
        return string.IsNullOrEmpty(slug) ? Guid.NewGuid().ToString("n")[..8] : slug;
    }
}
