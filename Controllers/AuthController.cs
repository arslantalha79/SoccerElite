using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using SoccerElite.Business.Abstract;
using SoccerElite.Models.DTOs;

namespace SoccerElite.Controllers;

public class AuthController : Controller
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    //kayıt işlemleri

    [HttpGet]
    public IActionResult Register()
    {
        // Boş bir DTO göndererek formun model ile eşleşmesini sağlıyoruz
        return View(new UserRegisterDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(UserRegisterDto userRegisterDto)
    {
        if (!ModelState.IsValid)
        {
            return View(userRegisterDto); 
        }

        var result = await _authService.RegisterAsync(userRegisterDto);

        if (!result)
        {
            ModelState.AddModelError("Username", "Bu kullanıcı adı zaten alınmış. Lütfen başka bir tane deneyiniz.");
            return View(userRegisterDto);
        }

        TempData["SuccessMessage"] = "Kayıt işlemi başarıyla tamamlandı! Şimdi giriş yapabilirsiniz.";
        return RedirectToAction("Login");
    }


    //giriş işlemleri

    [HttpGet]
    public IActionResult Login()
    {
        return View(new UserLoginDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(UserLoginDto userLoginDto)
    {
        if (!ModelState.IsValid)
            return View(userLoginDto);

        var user = await _authService.LoginAsync(userLoginDto);

        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre hatalı.");
            return View(userLoginDto);
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim("FullName", $"{user.FirstName} {user.LastName}") // EKLE
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        return RedirectToAction("Index", "Home");
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login", "Auth");
    }
}