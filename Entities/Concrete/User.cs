using SoccerElite.Entities.Abstract;

namespace SoccerElite.Entities.Concrete;

public class User : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    
    //Db'de hashlenmiş şifre tutuyoruz.
    public byte[] PasswordHash { get; set; } = Array.Empty<byte>();
    public byte[] PasswordSalt { get; set; } = Array.Empty<byte>();

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int Age { get; set; }
    public string SupportedTeam { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public Team? ManagedTeam { get; set; }
}