using SoccerElite.Entities.Enums;
using SoccerElite.Models.ViewModels;

namespace SoccerElite.Models.ViewModels;

public class MatchRoomTeamDto
{
    public int TeamId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ColorHex { get; set; } = "#000000";
    public int TeamRating { get; set; }
    public Formation Formation { get; set; }
    public TacticalStyle TacticalStyle { get; set; }
    public PlayMentality PlayMentality { get; set; }
    
    public List<MatchRoomPlayerDto> StartingEleven { get; set; } = new();
}