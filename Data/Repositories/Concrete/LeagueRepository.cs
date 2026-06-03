using SoccerElite.Entities.Concrete;
using SoccerElite.Data.Repositories.Abstract;

namespace SoccerElite.Data.Repositories.Concrete;

public class LeagueRepository : Repository<League>, ILeagueRepository
{
    public LeagueRepository(AppDbContext context) : base(context) { }
}