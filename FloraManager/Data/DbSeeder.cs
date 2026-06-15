using Microsoft.AspNetCore.Identity;

namespace FloraManager.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndUsersAsync(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "Admin", "Opiekun", "Gość" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            await CreateUserWithRoleAsync(userManager, "admin@floramanager.pl", configuration["SeedData:AdminPassword"], "Admin");
            await CreateUserWithRoleAsync(userManager, "opiekun@floramanager.pl", configuration["SeedData:OpiekunPassword"], "Opiekun");
            await CreateUserWithRoleAsync(userManager, "gosc@floramanager.pl", configuration["SeedData:GoscPassword"], "Gość");
        }

        private static async Task CreateUserWithRoleAsync(UserManager<ApplicationUser> userManager, string email, string? password, string role)
        {
            if (string.IsNullOrEmpty(password)) return;

            if (await userManager.FindByEmailAsync(email) == null)
            {
                var user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                }
            }
        }
    }
}