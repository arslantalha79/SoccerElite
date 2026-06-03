using SoccerElite.Entities.Concrete;
using SoccerElite.Data.Repositories.Abstract;
using Microsoft.EntityFrameworkCore;

namespace SoccerElite.Data.Repositories.Concrete;

public class TeamRepository : Repository<Team>, ITeamRepository
{
    public TeamRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Team?> GetTeamWithPlayersByUserIdAsync(int userId)
    {
        return await _context.Teams
            .Include(t => t.Players)
            .FirstOrDefaultAsync(t => t.UserId == userId);
    }

    public async Task<Team?> GetTeamWithPlayersByIdAsync(int teamId)
    {
        return await _context.Teams
            .Include(t => t.Players)
            .FirstOrDefaultAsync(t => t.Id == teamId);
    }
}