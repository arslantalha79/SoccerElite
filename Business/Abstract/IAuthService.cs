using SoccerElite.Entities.Concrete;
using SoccerElite.Models.DTOs;

namespace SoccerElite.Business.Abstract;
public interface IAuthService
{
    //Kayıt olma fonksiyonu
    Task<bool> RegisterAsync(UserRegisterDto userRegisterDto);

    //Giriş yapma fonksiyonu
    Task<User?> LoginAsync(UserLoginDto userLoginDto);
}