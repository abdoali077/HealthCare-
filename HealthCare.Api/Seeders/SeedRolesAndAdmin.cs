using HealthCare.Api.Models.User;
using Microsoft.AspNetCore.Identity;

namespace HealthCare.Api.Seeders
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<User>>();

            // 1️⃣ إنشاء Roles إذا مش موجودة
            string[] roles = new[] { "Admin", "Nurse", "Client" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
                    if (roleResult.Succeeded)
                        Console.WriteLine($"✅ Role created: {role}");
                    else
                        Console.WriteLine($"❌ Failed to create role {role}: {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");
                }
                else
                {
                    Console.WriteLine($"ℹ️ Role already exists: {role}");
                }
            }

            // 2️⃣ إنشاء Admin افتراضي إذا مش موجود
            string adminEmail = "admin@healthcare.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                var admin = new User
                {
                    FullName = "Default Admin",
                    Email = adminEmail,
                    UserName = adminEmail,
                    Role = "Admin",
                    IsEmailConfirmed = true,
                    IsApproved = true,
                    Address = "Default Address"
                };
                var createResult = await userManager.CreateAsync(admin, "Admin@1234");
                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                    Console.WriteLine($"✅ Admin user created: {adminEmail}");
                }
                else
                {
                    Console.WriteLine($"❌ Failed to create admin: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
                }
            }
            else
            {
                Console.WriteLine($"ℹ️ Admin user already exists: {adminEmail}");
            }

            // 3️⃣ إنشاء Nurse و Client إذا مش موجودين
            var usersToSeed = new[]
            {
                new { Email = "nurse@healthcare.com", FullName = "Default Nurse", Role = "Nurse", Password = "Nurse@1234" },
                new { Email = "client@healthcare.com", FullName = "Default Client", Role = "Client", Password = "Client@1234" }
            };

            foreach (var u in usersToSeed)
            {
                var existingUser = await userManager.FindByEmailAsync(u.Email);
                if (existingUser == null)
                {
                    var user = new User
                    {
                        FullName = u.FullName,
                        Email = u.Email,
                        UserName = u.Email,
                        Role = u.Role,
                        IsEmailConfirmed = true,
                        IsApproved = true,
                        Address = "Default Address"
                    };
                    var result = await userManager.CreateAsync(user, u.Password);
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, u.Role);
                        Console.WriteLine($"✅ User created: {u.Email} with role {u.Role}");
                    }
                    else
                    {
                        Console.WriteLine($"❌ Failed to create user {u.Email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                    }
                }
                else
                {
                    Console.WriteLine($"ℹ️ User already exists: {u.Email}");
                }
            }

            Console.WriteLine("🎉 Database seeding completed!");
        }
    }
}
