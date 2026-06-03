using SoccerElite.Entities.Concrete;

namespace SoccerElite.Data.Repositories.Abstract;

public interface ITeamRepository : IRepository<Team>
{
    // UserId'sine göre takımı ve içindeki oyuncuları getirir
    Task<Team?> GetTeamWithPlayersByUserIdAsync(int userId);

    Task<Team?> GetTeamWithPlayersByIdAsync(int teamId);
}