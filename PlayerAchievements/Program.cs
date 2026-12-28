using Microsoft.EntityFrameworkCore;
using PlayerAchievements;
using PlayerAchievements.Models;

using var context = new AchievementContext();
context.Database.Migrate();
AddExampleData(context);
UpdatePoints(context);
ShowScores(context);

// Kør de tre opslag igen efter migrationen.
ShowAchievements(context);

static void AddExampleData(AchievementContext context)
{
    if (context.Player.Any())
    {
        return;
    }

    var ember = new Player { Username = "Ember" };
    var frost = new Player { Username = "Frost" };
    var shadow = new Player { Username = "Shadow" };
    var firstSteps = new Achievement { Name = "First Steps", Description = "Complete the tutorial" };
    var treasure = new Achievement { Name = "Treasure Hunter", Description = "Find a hidden treasure" };
    var dragon = new Achievement { Name = "Dragon Slayer", Description = "Defeat a dragon" };
    var explorer = new Achievement { Name = "Explorer", Description = "Discover five areas" };

    DateTime unlockedAt = new DateTime(2026, 1, 15, 12, 0, 0);
    context.PlayerAchievement.AddRange(
        new PlayerAchievement { Player = ember, Achievement = firstSteps, UnlockedAt = unlockedAt },
        new PlayerAchievement { Player = ember, Achievement = treasure, UnlockedAt = unlockedAt.AddDays(1) },
        new PlayerAchievement { Player = ember, Achievement = dragon, UnlockedAt = unlockedAt.AddDays(2) },
        new PlayerAchievement { Player = frost, Achievement = firstSteps, UnlockedAt = unlockedAt },
        new PlayerAchievement { Player = frost, Achievement = explorer, UnlockedAt = unlockedAt.AddDays(1) },
        new PlayerAchievement { Player = shadow, Achievement = firstSteps, UnlockedAt = unlockedAt });

    context.SaveChanges();
}

static void ShowAchievements(AchievementContext context)
{
    List<string> emberAchievements = context.PlayerAchievement
        .Where(entry => entry.Player.Username == "Ember")
        .OrderBy(entry => entry.AchievementID)
        .Select(entry => entry.Achievement.Name)
        .ToList();
    Console.WriteLine($"Embers achievements: {string.Join(", ", emberAchievements)}");

    List<string> firstStepsPlayers = context.PlayerAchievement
        .Where(entry => entry.Achievement.Name == "First Steps")
        .OrderBy(entry => entry.Player.Username)
        .Select(entry => entry.Player.Username)
        .ToList();
    Console.WriteLine($"First Steps: {string.Join(", ", firstStepsPlayers)}");

    Console.WriteLine("Antal achievements:");
    var counts = context.Player
        .OrderBy(player => player.Username)
        .Select(player => new
        {
            player.Username,
            Count = player.PlayerAchievements.Count()
        })
        .ToList();

    foreach (var player in counts)
    {
        Console.WriteLine($"{player.Username}: {player.Count}");
    }
}

static void UpdatePoints(AchievementContext context)
{
    foreach (Achievement achievement in context.Achievement)
    {
        if (achievement.Name == "First Steps")
        {
            achievement.Points = 10;
        }
        else if (achievement.Name == "Treasure Hunter")
        {
            achievement.Points = 25;
        }
        else if (achievement.Name == "Dragon Slayer")
        {
            achievement.Points = 100;
        }
        else if (achievement.Name == "Explorer")
        {
            achievement.Points = 50;
        }
    }

    context.SaveChanges();
}

static void ShowScores(AchievementContext context)
{
    var scores = context.Player
        .Select(player => new
        {
            player.Username,
            Score = player.PlayerAchievements.Sum(entry => entry.Achievement.Points)
        })
        .OrderByDescending(player => player.Score)
        .ThenBy(player => player.Username)
        .ToList();

    Console.WriteLine("Score:");
    foreach (var player in scores)
    {
        Console.WriteLine($"{player.Username}: {player.Score}");
    }

    Console.WriteLine();
}
