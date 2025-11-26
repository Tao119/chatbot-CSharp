using MedicalChatBot.Domain.Entities;
using MedicalChatBot.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace MedicalChatBot.Infrastructure.Data;

public static class SeedData
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        try
        {
            // Check if data already exists
            var hospitalCount = await context.Database.ExecuteSqlRawAsync("SELECT COUNT(*) FROM hospitals");
            if (hospitalCount > 0)
                return; // Already seeded
        }
        catch
        {
            // If query fails, assume no data exists and continue
        }

        // Create sample hospital
        var hospitalId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var hospital = new Hospital
        {
            Id = hospitalId,
            Name = "Sample Medical Center",
            Address = "123 Healthcare Ave, Medical City, MC 12345",
            ContactEmail = "info@samplemedical.com",
            ContactPhone = "+1-555-0123",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Hospitals.Add(hospital);
        await context.SaveChangesAsync(); // Save to get the ID

        // Create admin user
        var adminUser = new User
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Email = "admin@samplemedical.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            FirstName = "System",
            LastName = "Administrator",
            Department = "Administration",
            Role = UserRole.SuperAdmin,
            HospitalId = hospitalId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Users.Add(adminUser);

        // Create staff user
        var staffUser = new User
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            Email = "staff@samplemedical.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Staff123!"),
            FirstName = "Medical",
            LastName = "Staff",
            Department = "General Medicine",
            Role = UserRole.Staff,
            HospitalId = hospitalId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Users.Add(staffUser);

        await context.SaveChangesAsync();
    }
}