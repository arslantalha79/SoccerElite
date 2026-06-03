using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoccerElite.Business.Abstract;
using System.Security.Claims;

namespace SoccerElite.Controllers;

[Authorize] // Sadece giriş yapanlar erişebilir
public class PlayersController : Controller
{
    private readonly ITeamService _teamService;

    public PlayersController(ITeamService teamService)
    {
        _teamService = teamService;
    }

    public async Task<IActionResult> Index()
    {
        string? currentUsername = User.FindFirst(ClaimTypes.Name)?.Value;

        if (string.IsNullOrEmpty(currentUsername))
        {
            return RedirectToAction("Login", "Auth");
        }

        var teamSquad = await _teamService.GetTeamSquadAsync(currentUsername);

        if (teamSquad == null || teamSquad.Players == null)
        {
            TempData["ErrorMessage"] = "Takımınız veya oyuncularınız bulunamadı.";
            return RedirectToAction("Index", "Home");
        }

        // Rating'e göre sıralama
        var sortedPlayers = teamSquad.Players.OrderByDescending(p => p.OverallRating).ToList();

        return View(sortedPlayers);
    }

    [HttpPost]
    public async Task<IActionResult> UpgradePlayer([FromBody] int playerId)
    {
        string? currentUsername = User.FindFirst(ClaimTypes.Name)?.Value;
        if (string.IsNullOrEmpty(currentUsername)) return Json(new { success = false, message = "Oturum süresi doldu." });

        var result = await _teamService.UpgradePlayerAsync(currentUsername, playerId);

        return Json(new { 
            success = result.IsSuccess, 
            message = result.Message,
            newRating = result.NewRating,
            newValue = result.NewValue.ToString("C0")
        });
    }
}