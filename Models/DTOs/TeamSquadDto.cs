using SoccerElite.Entities.Enums;

namespace SoccerElite.Models.DTOs;

public class TeamSquadDto
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string ColorHex { get; set; } = string.Empty;
    public Formation Formation { get; set; }
    public TacticalStyle TacticalStyle { get; set; }
    public PlayMentality PlayMentality { get; set; }
    public int TeamRating { get; set; }
    public List<PlayerMarketDto> Players { get; set; } = new List<PlayerMarketDto>();
}