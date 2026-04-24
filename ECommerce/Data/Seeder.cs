using ECommerce.Data.Models.Enums;
using ECommerce.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ECommerce.Data.Seeders
{
    public static class PlatformAdminSeeder
    {
        public static async Task SeedAsync(AppDbContext context, IConfiguration config)
        {
            bool adminExists = await context.Users
                .AnyAsync(u => u.Role == PlatformRole.Admin);

            if (adminExists)
            {
                Console.WriteLine("[Seed] Admin already exists. Skipping.");
                return;
            }

            string adminEmail = config["Seed:AdminEmail"]
                ?? throw new Exception("Seed:AdminEmail not configured.");
            string adminName = config["Seed:AdminName"]
                ?? throw new Exception("Seed:AdminName not configured.");
            string adminPassword = config["Seed:AdminPassword"]
                ?? throw new Exception("Seed:AdminPassword not configured.");

            // Constructor handles hashing automatically
            var admin = new User(adminEmail, adminName, adminPassword, "0000000000");

            // Promote to admin using your existing method
            admin.MakeAdmin();

            context.Users.Add(admin);
            await context.SaveChangesAsync();

            Console.WriteLine($"[Seed] Admin created → {adminName} ({adminEmail})");
        }
    }
}