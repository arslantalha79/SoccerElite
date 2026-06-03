using SoccerElite.Entities.Concrete;
using SoccerElite.Data.Repositories.Abstract;

namespace SoccerElite.Data.Repositories.Concrete;

public class LeagueStandingRepository : Repository<LeagueStanding>, ILeagueStandingRepository
{
    public LeagueStandingRepository(AppDbContext context) : base(context) { }
}