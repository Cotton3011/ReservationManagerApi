using Microsoft.EntityFrameworkCore;
using ReservationManagerApi.Models;

namespace ReservationManagerApi.Data;

/// <summary>
/// 開発用の初期データ投入
/// </summary>
public static class DbInitializer
{
    public static async Task InitializeAsync(ApplicationDbContext context)
    {
        await context.Database.MigrateAsync();

        // 管理者が未作成ならシードする
        if (!await context.Users.AnyAsync(u => u.Role == UserRole.Admin))
        {
            var admin = new User
            {
                Id = Guid.NewGuid(),
                Email = "admin@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role = UserRole.Admin,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.Users.Add(admin);
        }

        // サンプルリソース
        if (!await context.Resources.AnyAsync())
        {
            context.Resources.AddRange(
                new Resource
                {
                    Id = Guid.NewGuid(),
                    Name = "会議室A",
                    Description = "6名収容の会議室",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Resource
                {
                    Id = Guid.NewGuid(),
                    Name = "診察室1",
                    Description = "一般診察用",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
        }

        await context.SaveChangesAsync();
    }
}
