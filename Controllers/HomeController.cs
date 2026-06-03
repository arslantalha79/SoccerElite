using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoccerElite.Business.Abstract;
using SoccerElite.Data.Repositories.Abstract;
using SoccerElite.Models.ViewModels;
using System.Security.Claims;

namespace SoccerElite.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IUserRepository _userRepository;
    private readonly IFixtureService _fixtureService;

    public HomeController(IUserRepository userRepository, IFixtureService fixtureService)
    {
        _userRepository = userRepository;
        _fixtureService = fixtureService;
    }

    public async Task<IActionResult> Index()
    {
        string? currentUsername = User.FindFirst(ClaimTypes.Name)?.Value;
        if (string.IsNullOrEmpty(currentUsername)) return RedirectToAction("Login", "Auth");

        var allFixtures = await _fixtureService.GetMyTeamFixturesAsync(currentUsername);

        var viewModel = new HomeDashboardViewModel
        {
            // Oynanmamış en yakın tarihli ilk maç
            NextMatch = allFixtures.Where(f => !f.IsPlayed).OrderBy(f => f.MatchDate).FirstOrDefault(),
            
            // Sonraki oynanmamış maçlar (En fazla 5 tane)
            UpcomingMatches = allFixtures.Where(f => !f.IsPlayed).OrderBy(f => f.MatchDate).Skip(1).Take(5).ToList(),
            
            // Oynanmış son maçlar (En fazla 5 tane)
            PlayedMatches = allFixtures.Where(f => f.IsPlayed).OrderByDescending(f => f.MatchDate).Take(5).ToList()
        };

        return View(viewModel);
    }

    //cookie üzerinden giriş yapan kişinin bilgilerini çeken endpoint
    public async Task<IActionResult> Profile()
    {
        string? currentUsername = User.FindFirst(ClaimTypes.Name)?.Value; 

        if (string.IsNullOrEmpty(currentUsername))
        {
            return RedirectToAction("Login", "Auth");
        }

        var user = await _userRepository.GetUserWithTeamAsync(currentUsername);

        if (user == null)
        {
            return RedirectToAction("Login", "Auth");
        }

        var profileModel = new UserProfileViewModel
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Username = user.Username,
            Age = user.Age,
            SupportedTeam = user.SupportedTeam,
            Balance = user.Balance,
            TeamName = user.ManagedTeam?.Name ?? "Takım Yok",
            TeamColorHex = user.ManagedTeam?.ColorHex ?? "#000000",
            CreatedDate = user.CreatedDate
        };

        return View(profileModel);
    }
}