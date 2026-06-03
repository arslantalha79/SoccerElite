using SoccerElite.Entities.Concrete;
using SoccerElite.Data.Repositories.Abstract;

namespace SoccerElite.Data.Repositories.Concrete;

public class PlayerRepository : Repository<Player>, IPlayerRepository
{
    public PlayerRepository(AppDbContext context) : base(context)
    {
    }
}