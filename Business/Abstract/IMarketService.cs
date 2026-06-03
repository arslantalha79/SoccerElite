using SoccerElite.Entities.Enums;
using SoccerElite.Models.DTOs;

namespace SoccerElite.Business.Abstract;

public interface IMarketService
{
    //Açık pazardaki oyuncuları çeken fonksiyon
    Task<List<PlayerMarketDto>> GetOpenMarketPlayersAsync(string? searchTerm = null, Position? position = null);

    //Oyuncu satın alma fonksiyonu
    Task<(bool IsSuccess, string Message)> BuyPlayerAsync(int playerId, string username);
}