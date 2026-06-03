using SoccerElite.Models.DTOs;

namespace SoccerElite.Business.Abstract;

public interface IFixtureService
{
    Task<List<FixtureDto>> GetMyTeamFixturesAsync(string username);
}