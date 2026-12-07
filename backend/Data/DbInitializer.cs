using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineStoreApi.Auth;
using OnlineStoreApi.Models;

namespace OnlineStoreApi.Data;


public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<OnlineStoreApiContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

       
        await db.Database.ExecuteSqlRawAsync(
            "IF COL_LENGTH('Users', 'IsActive') IS NULL " +
            "ALTER TABLE Users ADD IsActive bit NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT 1;");

        foreach (var roleName in new[] { AppRoles.Admin, AppRoles.User })
        {
            if (!await db.Roles.AnyAsync(r => r.Name == roleName))
            {
                db.Roles.Add(new Role { Name = roleName });
            }
        }
        await db.SaveChangesAsync();

        var adminLogin = configuration["Seed:AdminLogin"];
        var adminPassword = configuration["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(adminLogin) || string.IsNullOrWhiteSpace(adminPassword))
        {
            return;
        }

        if (!await db.Users.AnyAsync(u => u.Login == adminLogin))
        {
            var adminRole = await db.Roles.FirstAsync(r => r.Name == AppRoles.Admin);
            var admin = new User
            {
                Login = adminLogin,
                RoleId = adminRole.Id,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            admin.PasswordHash = hasher.HashPassword(admin, adminPassword);
            db.Users.Add(admin);
            await db.SaveChangesAsync();
        }
    }
}
