namespace PlayerAchievements.Models;

public class Achievement
{
    public int AchievementID { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int Points { get; set; }
    public List<PlayerAchievement> PlayerAchievements { get; set; } = new();
}
