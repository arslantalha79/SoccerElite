using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoccerElite.Data.Repositories.Abstract;
using SoccerElite.Entities.Concrete;
using SoccerElite.Models.ViewModels;
using System.Security.Claims;

namespace SoccerElite.Controllers;

[Authorize]
public class MatchController : Controller
{
    private readonly IFixtureRepository _fixtureRepository;
    private readonly ITeamRepository _teamRepository;
    private readonly IUserRepository _userRepository;

    public MatchController(IFixtureRepository fixtureRepository, ITeamRepository teamRepository, IUserRepository userRepository)
    {
        _fixtureRepository = fixtureRepository;
        _teamRepository = teamRepository;
        _userRepository = userRepository;
    }

    public async Task<IActionResult> Index()
    {
        string? currentUsername = User.FindFirst(ClaimTypes.Name)?.Value;
        if (string.IsNullOrEmpty(currentUsername)) return RedirectToAction("Login", "Auth");

        var user = await _userRepository.GetAsync(u => u.Username == currentUsername);
        if (user == null) return RedirectToAction("Login", "Auth");


        var myTeam = await _teamRepository.GetAsync(t => t.UserId == user.Id);
        if (myTeam == null) return RedirectToAction("Index", "Home");

        // Oynanmamış en yakın maçı bul (Ev sahibi veya Deplasman olduğumuz)
        var nextMatch = await _fixtureRepository.GetQueryable()
            .Include(f => f.HomeTeam).ThenInclude(t => t.Players)
            .Include(f => f.AwayTeam).ThenInclude(t => t.Players)
            .Where(f => !f.IsPlayed && (f.HomeTeamId == myTeam.Id || f.AwayTeamId == myTeam.Id))
            .OrderBy(f => f.MatchDate)
            .FirstOrDefaultAsync();

        if (nextMatch == null)
        {
            TempData["ErrorMessage"] = "Yaklaşan bir maçınız bulunmuyor.";
            return RedirectToAction("Index", "Home");
        }

        // 18:45 te artık kadrolar açıklanıyor.
        var now = DateTime.Now;
        bool areLineupsRevealed = nextMatch.MatchDate.Date == now.Date && 
                                 (now.Hour == 18 && now.Minute >= 45 || now.Hour >= 19);

        var viewModel = new MatchRoomViewModel
        {
            MatchId = nextMatch.Id,
            MatchDate = nextMatch.MatchDate,
            IsCurrentUserHome = nextMatch.HomeTeamId == myTeam.Id,
            AreLineupsRevealed = areLineupsRevealed,
            
            HomeTeam = MapToDto(nextMatch.HomeTeam),
            AwayTeam = MapToDto(nextMatch.AwayTeam)
        };

        // Eğer 18.45 - 19.00 arası değilse kadrolar ve taktikler gizlenir.
        if (!areLineupsRevealed)
        {
            if (viewModel.IsCurrentUserHome)
                ClearOpponentData(viewModel.AwayTeam);
            else
                ClearOpponentData(viewModel.HomeTeam);
        }

        return View(viewModel);
    }

    private MatchRoomTeamDto MapToDto(Team team)
    {
        return new MatchRoomTeamDto
        {
            TeamId = team.Id,
            Name = team.Name,
            ColorHex = team.ColorHex,
            TeamRating = team.TeamRating,
            Formation = team.Formation,
            TacticalStyle = team.TacticalStyle,
            PlayMentality = team.PlayMentality,
            StartingEleven = team.Players.Where(p => p.IsFirstEleven)
                .Select(p => new MatchRoomPlayerDto
                {
                    Id = p.Id,
                    FullName = $"{p.FirstName} {p.LastName}",
                    OverallRating = p.OverallRating,
                    Position = p.PlayerPosition,
                    ImageUrl = p.ImageUrl
                }).ToList()
        };
    }

    // Kadrolar gizliyken rakip verilerini temizlememiz gerekiyor.
    private void ClearOpponentData(MatchRoomTeamDto opponent)
    {
        opponent.StartingEleven.Clear();
    }
}