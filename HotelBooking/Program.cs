using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using HotelBooking.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();
builder.Services.AddMemoryCache();
builder.Services.AddSession();

builder.Services.AddDbContext<HotelDbContext>(opts => {
    opts.UseSqlServer(builder.Configuration["ConnectionStrings:HotelConnection"]);
});

builder.Services.AddDbContext<AppIdentityDbContext>(opts => {
    opts.UseSqlServer(builder.Configuration["ConnectionStrings:IdentityConnection"]);
});

builder.Services.AddIdentity<IdentityUser, IdentityRole>(opts => {
    opts.Password.RequiredLength = 8;
    opts.Password.RequireNonAlphanumeric = false;
    opts.Password.RequireLowercase = true;
    opts.Password.RequireUppercase = true;
    opts.Password.RequireDigit = true;
    opts.User.RequireUniqueEmail = true;
}).AddEntityFrameworkStores<AppIdentityDbContext>();

builder.Services.AddScoped<IHotelRepository, EFHotelRepository>();

var app = builder.Build();

app.UseStaticFiles();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultControllerRoute();
app.MapHub<HotelBooking.Hubs.RoomHub>("/roomHub");
SeedData.EnsurePopulated(app);

await IdentitySeedData.CreateAdminAccount(app.Services);

app.Run();