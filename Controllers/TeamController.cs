using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoccerElite.Business.Abstract;
using SoccerElite.Entities.Concrete;
using SoccerElite.Models.DTOs;
using System.Security.Claims; // Bu using gerekli

namespace SoccerElite.Controllers;

[Authorize] 
public class TeamController : Controller
{
    private readonly ITeamService _teamService;

    public TeamController(ITeamService teamService)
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

        if (teamSquad == null)
        {
            TempData["ErrorMessage"] = "Takım bilgileriniz bulunamadı. Lütfen giriş yaptığınızdan emin olun.";
            return RedirectToAction("Index", "Home");
        }

        return View(teamSquad);
    }

    [HttpPost]
    public async Task<IActionResult> SaveTactics([FromBody] SaveTacticsRequest request)
    {
        string? currentUsername = User.FindFirst(ClaimTypes.Name)?.Value;

        if (string.IsNullOrEmpty(currentUsername))
        {
            return Json(new { success = false, message = "Oturum süreniz dolmuş!" });
        }

        var result = await _teamService.SaveTacticsAsync(currentUsername, request.StarterIds, request.Formation, request.TacticalStyle, request.PlayMentality);

        return Json(new { 
            success = result.IsSuccess, 
            newRating = result.NewRating, 
            message = result.Message 
        });
    }
}