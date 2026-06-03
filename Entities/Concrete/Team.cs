using SoccerElite.Entities.Abstract;
using SoccerElite.Entities.Enums;

namespace SoccerElite.Entities.Concrete;

public class Team : BaseEntity
{
    //takım adı
    public string Name { get; set; } = string.Empty;
    //takım rengi
    public string ColorHex { get; set; } = string.Empty;

    // Takımın genel gücü (İlk 11 ve yedeklere göre hesaplanıp buraya yazılacak)
    public int TeamRating { get; set; } = 0;

    public Formation Formation { get; set; } = Formation.FourFourTwo; // Varsayılan
    public PlayMentality PlayMentality { get; set; } = PlayMentality.Balanced; // Varsayılan
    public TacticalStyle TacticalStyle { get; set; } = TacticalStyle.Possession; // Varsayılan

    //one-to-one ilişki --> Kullanıcı-Takım
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    // Takımın sahip olduğu oyuncuların listesi
    public ICollection<Player> Players { get; set; } = new List<Player>();
}