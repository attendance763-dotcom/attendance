using AttendanceSystem.Shared.Models;
using Microsoft.Extensions.Logging;

namespace AttendanceSystem.API.Services;

public class DatabaseSeeder
{
    private readonly UserService _userService;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(UserService userService, ILogger<DatabaseSeeder> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        try
        {
            // Check if admin already exists
            var existingAdmin = await _userService.GetByUsernameAsync("admin");
            if (existingAdmin != null)
            {
                _logger.LogInformation("Admin user already exists, skipping seed.");
                return;
            }

            // Create default admin user
            var adminUser = new User
            {
                Username = "admin",
                Email = "admin@attendance.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123456"),
                Role = User.AdminRole,
                CreatedAt = DateTime.UtcNow
            };

            await _userService.CreateAsync(adminUser);
            _logger.LogInformation("Admin user seeded successfully. Username: admin, Password: Admin@123456");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error seeding database: {ex.Message}");
            // Don't throw - allow app to start even if seeding fails
        }
    }
}
