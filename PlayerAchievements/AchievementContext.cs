using Microsoft.EntityFrameworkCore;
using PlayerAchievements.Models;

namespace PlayerAchievements;

public class AchievementContext : DbContext
{
    public DbSet<Player> Player => Set<Player>();
    public DbSet<Achievement> Achievement => Set<Achievement>();
    public DbSet<PlayerAchievement> PlayerAchievement => Set<PlayerAchievement>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite("Data Source=Achievements.db;Foreign Keys=True");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PlayerAchievement>()
            .HasKey(entry => new { entry.PlayerID, entry.AchievementID });
    }
}
