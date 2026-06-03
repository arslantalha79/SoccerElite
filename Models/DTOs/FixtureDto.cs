namespace SoccerElite.Models.DTOs;

public class FixtureDto
{
    public int Week { get; set; }
    public string HomeTeamName { get; set; } = null!;
    public string AwayTeamName { get; set; } = null!;
    public string? Score { get; set; }
    public DateTime MatchDate { get; set; }
    public bool IsPlayed { get; set; }
}