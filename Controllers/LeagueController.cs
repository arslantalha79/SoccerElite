using Microsoft.AspNetCore.Mvc;
using SoccerElite.Business.Abstract;
using System.Security.Claims;

namespace SoccerElite.Controllers;

// [ApiController] ve [Route] kaldırıldı ki standart Controller gibi çalışsın
public class LeagueController : Controller 
{
    private readonly ILeagueService _leagueService;

    public LeagueController(ILeagueService leagueService)
    {
        _leagueService = leagueService;
    }

    //liglerin görüntülendiği sayfa

    public async Task<IActionResult> Index()
    {
        var leagues = await _leagueService.GetAllLeaguesAsync();
        return View(leagues);
    }

    //görüntülenmek istenen ligin görüntülendiği sayfa
    public async Task<IActionResult> Dashboard(int id)
    {
        var data = await _leagueService.GetLeagueDashboardAsync(id);
        return View(data);
    }


    //lig kurma endpointi
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] string leagueName)
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value;
        if (username == null) return Unauthorized();

        var result = await _leagueService.CreateLeagueAsync(username, leagueName);
        return result.IsSuccess ? Ok(result) : BadRequest(result.Message);
    }

    
    //lige katılma endpointi
    [HttpPost]
    public async Task<IActionResult> Join([FromBody] string inviteCode)
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value;
        if (username == null) return Unauthorized();

        var result = await _leagueService.JoinLeagueAsync(username, inviteCode);
        return result.IsSuccess ? Ok(result) : BadRequest(result.Message);
    }


    //sezonu başlatan fonksiyon ---> sadece creatorId çalıştırabilir bu endpointi
    [HttpPost]
    public async Task<IActionResult> StartSeason(int leagueId)
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value;
        if (username == null) return Unauthorized();

        var result = await _leagueService.StartSeasonAsync(username, leagueId);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }


    //currentweekin oynatıldığı endpoint
    [HttpPost("play-week/{leagueId}")]
    public async Task<IActionResult> PlayWeek(int leagueId)
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value;
        if (username == null) return Unauthorized();

        var result = await _leagueService.PlayWeekAsync(leagueId);
        return result.IsSuccess ? Ok(result.Message) : BadRequest(result.Message);
    }
}