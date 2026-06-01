using ContactManagementApp.WebUI.Models;

namespace ContactManagementApp.WebUI.Data
{

    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (context.Users.Any()) return;

            var admin = new User
            {
                Username = "Admin",
                Email = "admin@app.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role = "Administrator",
                CreatedAt = DateTime.UtcNow
            };

            context.Users.Add(admin);
            await context.SaveChangesAsync();
        }
    }
}