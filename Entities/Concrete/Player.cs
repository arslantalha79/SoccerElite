using SoccerElite.Entities.Abstract;
using SoccerElite.Entities.Enums;

namespace SoccerElite.Entities.Concrete;

public class Player : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int Age { get; set; }
    
    public Position PlayerPosition { get; set; } 

    // Yetenekler (1-99 arası)
    public int Pace { get; set; }      // Hız
    public int Shooting { get; set; }  // Şut
    public int Passing { get; set; }   // Pas
    public int Dribbling { get; set; } // Çalım
    public int Defending { get; set; } // Defans
    public int Physical { get; set; }  // Fizik
    public int OverallRating { get; set; } 
    public decimal MarketValue { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsFirstEleven { get; set; } = false;
    public int? TeamId { get; set; }
    public Team? Team { get; set; }
}