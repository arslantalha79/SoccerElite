using SoccerElite.Entities.Enums;
using SoccerElite.Models.DTOs;

namespace SoccerElite.Business.Abstract;

public interface ITeamService
{
    // Takım kadrosunu getirir
    Task<TeamSquadDto?> GetTeamSquadAsync(string username);
    
    // Takım reytingini hesaplar ve veritabanına kaydeder
    Task<int> RecalculateTeamRatingAsync(int teamId);

    //Takıma ait taktikleri ve ilk 11'i kaydeder.
    Task<(bool IsSuccess, int NewRating, string Message)> SaveTacticsAsync(string username, List<int> starterPlayerIds, Formation formation, TacticalStyle tacticalStyle, PlayMentality playMentality);

    //Oyuncu geliştirme fonksiyonu
    Task<(bool IsSuccess, string Message, int NewRating, decimal NewValue)> UpgradePlayerAsync(string username, int playerId);
}