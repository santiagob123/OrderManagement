using Microsoft.AspNetCore.Identity;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedIdentityAsync(UserManager<OrderUser> userManager, RoleManager<IdentityRole<int>> roleManager)
    {
        // Seed Roles
        string[] roleNames = { "Admin", "User" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole<int> { Name = roleName });
            }
        }

        // Seed Default Admin
        var adminUser = await userManager.FindByNameAsync("admin");
        if (adminUser == null)
        {
            adminUser = new OrderUser
            {
                UserName = "admin",
                Email = "admin@restaurant.com",
                FirstName = "Admin",
                LastName = "System",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(adminUser, "Admin123!");
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }

        // Seed Default Waiter
        var waiterUser = await userManager.FindByNameAsync("waiter");
        if (waiterUser == null)
        {
            waiterUser = new OrderUser
            {
                UserName = "waiter",
                Email = "waiter@restaurant.com",
                FirstName = "Juan",
                LastName = "Perez",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(waiterUser, "Waiter123!");
            await userManager.AddToRoleAsync(waiterUser, "User");
        }
    }
}
