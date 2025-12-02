
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace StudentManagementSystem.Model
{
    public static class DbInitializer
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var Configuration = serviceProvider.GetService<IConfiguration>();
            var loggerFactory = serviceProvider.GetService<ILoggerFactory>();
            var dblogger = loggerFactory?.CreateLogger("DbInitializer");

            string[] roleNames = { "Admin", "Teacher", "Student" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var createRoleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                    if(!createRoleResult.Succeeded)
                    {
                        dblogger?.LogWarning("Failed to create role{ROle}. Errors: {Errors}", roleName, string.Join(",", createRoleResult.Errors.Select(e => e.Description)));
                            
                    }
                }
            }

            string adminEmail = Configuration?.GetValue<string>("Seed:AdminEmail") ?? "admin@example.com";
            string adminPassword = Configuration?.GetValue<string>("Seed:AdminPassword") ?? "Admin@123";

             var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                var newAdminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                
                var createAdminUser = await userManager.CreateAsync(newAdminUser, adminPassword);
                if (createAdminUser.Succeeded)
                {
                    var addToRoleResult = await userManager.AddToRoleAsync(newAdminUser, "Admin");
                }
            }
        }
    }
}

