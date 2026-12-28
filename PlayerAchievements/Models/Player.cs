namespace PlayerAchievements.Models;

public class Player
{
    public int PlayerID { get; set; }
    public string Username { get; set; } = "";
    public List<PlayerAchievement> PlayerAchievements { get; set; } = new();
}
