namespace PlayerAchievements.Models;

public class PlayerAchievement
{
    public int PlayerID { get; set; }
    public int AchievementID { get; set; }
    public DateTime UnlockedAt { get; set; }

    public Player Player { get; set; } = null!;
    public Achievement Achievement { get; set; } = null!;
}
