using SoccerElite.Entities.Abstract;

namespace SoccerElite.Entities.Concrete;

public class Fixture : BaseEntity
{
    public int LeagueId { get; set; }
    public League League { get; set; } = null!;
    public int Week { get; set; }     
    public DateTime MatchDate { get; set; } 

    //ev sahibi
    public int HomeTeamId { get; set; }
    public Team HomeTeam { get; set; } = null!;

    //rakip takım
    public int AwayTeamId { get; set; }
    public Team AwayTeam { get; set; } = null!;

    public int? HomeScore { get; set; }
    public int? AwayScore { get; set; }
    //maçın oynanma bilgisi
    public bool IsPlayed { get; set; } = false; 
    //18.45 için gerekli bir field
    public bool IsLineupLocked { get; set; } = false; 
}