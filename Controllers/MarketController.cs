using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoccerElite.Business.Abstract;
using SoccerElite.Entities.Enums;
using System.Security.Claims;

namespace SoccerElite.Controllers;

[Authorize]
public class MarketController : Controller
{
    private readonly IMarketService _marketService;

    public MarketController(IMarketService marketService)
    {
        _marketService = marketService;
    }

    public async Task<IActionResult> Index(string? searchTerm, Position? position)
    {
        var players = await _marketService.GetOpenMarketPlayersAsync(searchTerm, position);
        
        ViewBag.SearchTerm = searchTerm;
        ViewBag.Position = position;

        return View(players);
    }


    //oyuncu satın alma fonksiyonumuz (endpointimiz)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BuyPlayer(int playerId)
    {
        string? currentUsername = User.FindFirst(ClaimTypes.Name)?.Value;

        if (string.IsNullOrEmpty(currentUsername))
        {
            return RedirectToAction("Login", "Auth");
        }

        var result = await _marketService.BuyPlayerAsync(playerId, currentUsername);

        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.Message;
        }
        else
        {
            TempData["SuccessMessage"] = result.Message;
        }

        return RedirectToAction("Index");
    }
}