using SoccerElite.Entities.Concrete;
using SoccerElite.Data.Repositories.Abstract;
using Microsoft.EntityFrameworkCore;

namespace SoccerElite.Data.Repositories.Concrete;

public class FixtureRepository : Repository<Fixture>, IFixtureRepository
{
    public FixtureRepository(AppDbContext context) : base(context) { }

    public async Task<List<Fixture>> GetTeamFixturesWithTeamsAsync(int teamId)
    {
        // Include ile rakip takım bilgilerini sorguya dahil ediyoruz
        return await _context.Fixtures
            .Include(f => f.HomeTeam)
            .Include(f => f.AwayTeam)
            .Where(f => f.HomeTeamId == teamId || f.AwayTeamId == teamId)
            .OrderBy(f => f.MatchDate)
            .ToListAsync();
    }
}