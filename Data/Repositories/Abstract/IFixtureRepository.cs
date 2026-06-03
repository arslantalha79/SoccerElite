using SoccerElite.Entities.Concrete;

namespace SoccerElite.Data.Repositories.Abstract;

public interface IFixtureRepository : IRepository<Fixture>
{
    Task<List<Fixture>> GetTeamFixturesWithTeamsAsync(int teamId);
}