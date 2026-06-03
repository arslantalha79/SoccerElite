using SoccerElite.Entities.Enums;

namespace SoccerElite.Models.ViewModels;

public class MatchRoomViewModel
{
    public int MatchId { get; set; }
    public DateTime MatchDate { get; set; }
    public bool IsCurrentUserHome { get; set; }
    public bool AreLineupsRevealed { get; set; } 

    public MatchRoomTeamDto HomeTeam { get; set; } = new();
    public MatchRoomTeamDto AwayTeam { get; set; } = new();
}



