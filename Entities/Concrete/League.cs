using SoccerElite.Entities.Abstract;

namespace SoccerElite.Entities.Concrete;

public class League : BaseEntity
{
    public string Name { get; set; } = null!;
    
    //lig kodu
    public string InviteCode { get; set; } = null!;
    
    //ligi kuran kullanıcı
    public int CreatorId { get; set; } 
    
    public bool IsSeasonStarted { get; set; } = false;
    public bool IsSeasonFinished { get; set; } = false;
    public int CurrentWeek { get; set; } = 0;

    //ligi kuran kişi foreign key
    public User Creator { get; set; } = null!;
    //lige katılan kişiler foreign key
    public ICollection<LeagueStanding> Standings { get; set; } = new List<LeagueStanding>();
}