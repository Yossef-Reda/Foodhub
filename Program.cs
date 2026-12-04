using FoodHub.Binders;
using FoodHub.Data;
using FoodHub.Filters;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    // S2: الـ Custom Model Binder في أول القائمة عشان ياخد الأولوية
    options.ModelBinderProviders.Insert(0, new FlexibleDecimalModelBinderProvider());

    // S3: Global Action Filter — بيشتغل على كل Action في المشروع
    options.Filters.Add<ActionTimingFilter>();
});

// S4: URLs بحروف صغيرة → /admin/restaurants بدل /Admin/Restaurants (أحسن للـ SEO)
builder.Services.AddRouting(options => options.LowercaseUrls = true);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// S4: الترتيب مهم — الأكثر تحديداً الأول، والـ default في الآخر

// (1) Areas: /admin → Dashboard (مش Home — مفيش HomeController في الـ Admin)
//     {area:exists} = Constraint: يتطابق بس لو فيه Area بالاسم ده فعلاً
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

// (2) SEO: /r/pizza-corner بدل /Restaurants/Details/2
//     regex → حروف صغيرة وأرقام وشَرطة بس، غير كده الـ route مش هيتطابق
app.MapControllerRoute(
    name: "restaurant",
    pattern: "r/{slug:regex(^[a-z0-9-]+$)}",
    defaults: new { controller = "Restaurants", action = "Details" });

// (3) SEO: /cuisine/pizza بدل /Restaurants?category=pizza
//     الـ URL مفيهوش controller/action → بنحددهم إحنا في defaults
app.MapControllerRoute(
    name: "cuisine",
    pattern: "cuisine/{category:regex(^[a-z0-9-]+$)}",
    defaults: new { controller = "Restaurants", action = "Index" });

// (4) Default — دايماً في الآخر
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
