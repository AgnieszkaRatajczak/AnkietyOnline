using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AnkietyOnline.Data
{
    public class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await context.Database.MigrateAsync();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            string[] roles = { "Ankieter", "Respondent" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            const string ankieterEmail = "ankieter@demo.pl";
            const string ankieterPassword = "Ankieter123!";

            var ankieter = await userManager.FindByEmailAsync(ankieterEmail);

            if (ankieter == null)
            {
                ankieter = new IdentityUser
                {
                    UserName = ankieterEmail,
                    Email = ankieterEmail,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(ankieter, ankieterPassword);
            }

            if (!await userManager.IsInRoleAsync(ankieter, "Ankieter"))
            {
                await userManager.AddToRoleAsync(ankieter, "Ankieter");
            }
        }

    }
}
