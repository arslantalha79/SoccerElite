using SoccerElite.Entities.Enums;

namespace SoccerElite.Entities.Concrete;

public class SaveTacticsRequest 
{
    public List<int> StarterIds { get; set; } = new List<int>();
    public Formation Formation { get; set; }
    public TacticalStyle TacticalStyle { get; set; }
    public PlayMentality PlayMentality { get; set; }
}