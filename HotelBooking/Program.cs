using Microsoft.EntityFrameworkCore;
using HotelBooking.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddMemoryCache();
builder.Services.AddSession();

builder.Services.AddDbContext<HotelDbContext>(opts => {
    opts.UseSqlServer(builder.Configuration["ConnectionStrings:HotelConnection"]);
});

builder.Services.AddScoped<IHotelRepository, EFHotelRepository>();

var app = builder.Build();

app.UseStaticFiles();
app.UseSession();
app.MapDefaultControllerRoute();


SeedData.EnsurePopulated(app);

app.Run();