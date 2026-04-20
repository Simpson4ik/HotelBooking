using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;

namespace HotelBooking.Data
{
    public static class IdentitySeedData
    {
        public static async Task CreateAdminAccount(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            string[] roles = new[] { "Admin", "Client" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            string adminEmail = "admin@hotel.com";
            string adminPassword = "Admin123";

            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                IdentityUser user = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail
                };

                IdentityResult result = await userManager.CreateAsync(user, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Admin");
                }
            }
        }
    }
}