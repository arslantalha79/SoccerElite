using SoccerElite.Business.Abstract;
using SoccerElite.Data.Repositories.Abstract;
using SoccerElite.Models.DTOs;

namespace SoccerElite.Business.Concrete;

public class FixtureManager : IFixtureService
{
    private readonly IFixtureRepository _fixtureRepository;
    private readonly IUserRepository _userRepository;
    private readonly ITeamRepository _teamRepository;

    public FixtureManager(IFixtureRepository fixtureRepository, IUserRepository userRepository, ITeamRepository teamRepository)
    {
        _fixtureRepository = fixtureRepository;
        _userRepository = userRepository;
        _teamRepository = teamRepository;
    }

    public async Task<List<FixtureDto>> GetMyTeamFixturesAsync(string username)
    {
        var user = await _userRepository.GetAsync(u => u.Username == username);
        if (user == null) return new List<FixtureDto>();

        var team = await _teamRepository.GetAsync(t => t.UserId == user.Id);
        if (team == null) return new List<FixtureDto>();

        var fixtures = await _fixtureRepository.GetTeamFixturesWithTeamsAsync(team.Id);

        return fixtures.Select(f => new FixtureDto
        {
            Week = f.Week,
            HomeTeamName = f.HomeTeam.Name,
            AwayTeamName = f.AwayTeam.Name,
            Score = f.IsPlayed ? $"{f.HomeScore} - {f.AwayScore}" : "Oynanmadı",
            MatchDate = f.MatchDate,
            IsPlayed = f.IsPlayed
        }).ToList();
    }
}