using SoccerElite.Business.Abstract;
using SoccerElite.Data.Repositories.Abstract;
using SoccerElite.Entities.Concrete;
using SoccerElite.Helpers;
using SoccerElite.Models.DTOs;

namespace SoccerElite.Business.Concrete;

public class AuthManager : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ITeamRepository _teamRepository;

    public AuthManager(IUserRepository userRepository, ITeamRepository teamRepository)
    {
        _userRepository = userRepository;
        _teamRepository = teamRepository;
    }

    public async Task<User?> LoginAsync(UserLoginDto userLoginDto)
    {
        //kullanıcı kontrolü
        var userToCheck = await _userRepository.GetAsync(u => u.Username == userLoginDto.Username);
        
        if (userToCheck == null)
        {
            return null; // Kullanıcı bulunamadı
        }

        //Şifre doğrulaması yapıyoruz
        if (!HashingHelper.VerifyPasswordHash(userLoginDto.Password, userToCheck.PasswordHash, userToCheck.PasswordSalt))
        {
            return null; 
        }

        return userToCheck;
    }

    public async Task<bool> RegisterAsync(UserRegisterDto userRegisterDto)
    {
        // İŞ KURALI: Kullanıcı adı mevcut mu ona bakıyoruz
        var userExists = await _userRepository.AnyAsync(u => u.Username == userRegisterDto.Username);
        if (userExists)
        {
            return false; 
        }

        HashingHelper.CreatePasswordHash(userRegisterDto.Password, out byte[] passwordHash, out byte[] passwordSalt);

        var newUser = new User
        {
            Username = userRegisterDto.Username,
            FirstName = userRegisterDto.FirstName,
            LastName = userRegisterDto.LastName,
            Age = userRegisterDto.Age,
            SupportedTeam = userRegisterDto.SupportedTeam,
            PasswordHash = passwordHash,
            PasswordSalt = passwordSalt,
            Balance = 5000m
        };

        var newTeam = new Team
        {
            Name = userRegisterDto.TeamName,
            ColorHex = userRegisterDto.TeamColorHex,
            User = newUser
        };

        await _userRepository.AddAsync(newUser);
        await _teamRepository.AddAsync(newTeam);
        await _userRepository.SaveChangesAsync();

        return true;
    }
}