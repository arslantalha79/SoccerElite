namespace SoccerElite.Models.ViewModels;

public class UserProfileViewModel
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public int Age { get; set; }
    public string SupportedTeam { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string TeamColorHex { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}