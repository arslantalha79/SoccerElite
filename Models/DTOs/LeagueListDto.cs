namespace SoccerElite.Models.DTOs;

public class LeagueListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int TeamCount { get; set; }
    public bool IsSeasonStarted { get; set; }
    public string InviteCode { get; set; } = null!;
    public string CreatorName { get; set; } = null!;
}