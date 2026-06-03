namespace SoccerElite.Models.DTOs;

public class LeagueDashboardDto
{
    public int LeagueId { get; set; }
    public string LeagueName { get; set; } = null!;
    public int CurrentWeek { get; set; }
    public bool IsSeasonStarted { get; set; }
    public List<LeagueStandingDto> Standings { get; set; } = new();
    public List<FixtureDto> Fixtures { get; set; } = new();
}


