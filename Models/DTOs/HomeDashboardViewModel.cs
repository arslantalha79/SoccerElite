using SoccerElite.Models.DTOs;

namespace SoccerElite.Models.ViewModels;

public class HomeDashboardViewModel
{
    public FixtureDto? NextMatch { get; set; }
    public List<FixtureDto> UpcomingMatches { get; set; } = new();
    public List<FixtureDto> PlayedMatches { get; set; } = new();
}