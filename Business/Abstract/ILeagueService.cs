using SoccerElite.Models.DTOs;

namespace SoccerElite.Business.Abstract;

public interface ILeagueService
{
    //Lig merkezi sayfası için --> sisteme kayıtlı tüm ligleri çeken fonksiyon
    Task<List<LeagueListDto>> GetAllLeaguesAsync();

    //GetById diyebiliriz --> Seçilen ligin detaylarını çektiğimiz fonksiyon
    Task<LeagueDashboardDto> GetLeagueDashboardAsync(int leagueId);

    //aktif tüm liglerdeki maçları oynatacak fonksiyon
    Task PlayAllActiveLeaguesAsync();

    //Haftayı oynat fonksiyonu
    Task<(bool IsSuccess, string Message)> PlayWeekAsync(int leagueId);


    // Lig Kurma İmzasını Ekliyoruz
    Task<(bool IsSuccess, string Message, string InviteCode)> CreateLeagueAsync(string username, string leagueName);

    //Lige katılma fonksiyonu --> 50 coin (Katılan kişi kod girecek)
    Task<(bool IsSuccess, string Message)> JoinLeagueAsync(string username, string inviteCode);

    //Sezonu başlatma fonksiyonu
    Task<(bool IsSuccess, string Message)> StartSeasonAsync(string username, int leagueId);
}