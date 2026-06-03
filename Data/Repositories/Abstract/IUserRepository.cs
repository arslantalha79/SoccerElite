using SoccerElite.Entities.Concrete;

namespace SoccerElite.Data.Repositories.Abstract;

public interface IUserRepository : IRepository<User>
{
    //kullanıcı ve takım bilgisi çekiyoruz --> include()
    Task<User?> GetUserWithTeamAsync(string username);
}