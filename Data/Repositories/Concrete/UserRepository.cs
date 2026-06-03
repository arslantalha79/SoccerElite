using SoccerElite.Entities.Concrete;
using SoccerElite.Data.Repositories.Abstract;
using Microsoft.EntityFrameworkCore;

namespace SoccerElite.Data.Repositories.Concrete;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }


    public async Task<User?> GetUserWithTeamAsync(string username)
    {
        // Include sayesinde User tablosu ile Team tablosunu birleştirip (Join) getiriyoruz.
        return await _context.Users
            .Include(u => u.ManagedTeam)
            .FirstOrDefaultAsync(u => u.Username == username);
    }
}