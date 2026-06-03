using SoccerElite.Entities.Abstract;

namespace SoccerElite.Entities.Concrete;

public class LeagueStanding : BaseEntity
{
    public int LeagueId { get; set; }
    public League League { get; set; } = null!;

    public int TeamId { get; set; }
    public Team Team { get; set; } = null!;

    // Puan Durumu İstatistikleri
    public int Played { get; set; } = 0; // Oynanan Maç
    public int Won { get; set; } = 0;    // Galibiyet
    public int Drawn { get; set; } = 0;  // Beraberlik
    public int Lost { get; set; } = 0;   // Mağlubiyet
    
    public int GoalsFor { get; set; } = 0;     // Atılan Gol (AG)
    public int GoalsAgainst { get; set; } = 0; // Yenilen Gol (YG)
    
    // Puan hesaplaması: (Won * 3) + (Drawn * 1)
    public int Points { get; set; } = 0; 
    
    // Averaj: GoalsFor - GoalsAgainst
    public int GoalDifference => GoalsFor - GoalsAgainst; 
}