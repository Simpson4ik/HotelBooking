using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
namespace HotelBooking.Data
{
    public static class SeedData
    {
        public static void EnsurePopulated(IApplicationBuilder app)
        {
            HotelDbContext context = app.ApplicationServices
                .CreateScope().ServiceProvider.GetRequiredService<HotelDbContext>();

            if (context.Database.GetPendingMigrations().Any())
            {
                context.Database.Migrate();
            }

            if (!context.Rooms.Any())
            {
                context.Rooms.AddRange(
                    new Room { Name = "Стандарт", Description = "Затишний номер для базового відпочинку", Category = "Одномісний", PricePerNight = 1200.00m },
                    new Room { Name = "Покращений Стандарт", Description = "Просторий номер з видом на місто", Category = "Двомісний", PricePerNight = 1800.00m },
                    new Room { Name = "Напівлюкс", Description = "Номер з великим ліжком та зоною для відпочинку", Category = "Двомісний", PricePerNight = 2500.00m },
                    new Room { Name = "Сімейний Люкс", Description = "Двокімнатний номер для всієї родини", Category = "Сімейний", PricePerNight = 4000.00m },
                    new Room { Name = "Президентські Апартаменти", Description = "Розкішні апартаменти з панорамними вікнами", Category = "VIP", PricePerNight = 9500.00m }
                );
                context.SaveChanges();
            }
        }
    }
}