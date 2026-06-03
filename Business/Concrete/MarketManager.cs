using SoccerElite.Business.Abstract;
using SoccerElite.Data.Repositories.Abstract;
using SoccerElite.Entities.Enums;
using SoccerElite.Models.DTOs;

namespace SoccerElite.Business.Concrete;

public class MarketManager : IMarketService
{
    private readonly IPlayerRepository _playerRepository;
    private readonly IUserRepository _userRepository;

    public MarketManager(IPlayerRepository playerRepository, IUserRepository userRepository)
    {
        _playerRepository = playerRepository;
        _userRepository = userRepository;
    }

    public async Task<List<PlayerMarketDto>> GetOpenMarketPlayersAsync(string? searchTerm = null, Position? position = null)
    {
        var freePlayers = await _playerRepository.GetAllAsync(p => p.TeamId == null);

        // İsim veya soyisme göre arama filtresi
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            freePlayers = freePlayers.Where(p => 
                p.FirstName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) || 
                p.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        // Mevki filtresi
        if (position.HasValue)
        {
            freePlayers = freePlayers.Where(p => p.PlayerPosition == position.Value).ToList();
        }

        return freePlayers.Select(p => new PlayerMarketDto
        {
            Id = p.Id,
            FullName = $"{p.FirstName} {p.LastName}",
            Age = p.Age,
            PlayerPosition = p.PlayerPosition,
            OverallRating = p.OverallRating,
            MarketValue = p.MarketValue,
            ImageUrl = p.ImageUrl,
            Pace = p.Pace,
            Shooting = p.Shooting,
            Passing = p.Passing,
            Dribbling = p.Dribbling,
            Defending = p.Defending,
            Physical = p.Physical
        }).OrderByDescending(p => p.OverallRating).ToList();
    }

    //oyuncu transfer etme fonksiyonumuz.
    public async Task<(bool IsSuccess, string Message)> BuyPlayerAsync(int playerId, string username)
    {
        var player = await _playerRepository.GetAsync(p => p.Id == playerId);
        if (player == null || player.TeamId != null)
        {
            return (false, "Bu oyuncu artık transfer pazarında değil!");
        }

        var user = await _userRepository.GetUserWithTeamAsync(username);
        if (user == null || user.ManagedTeam == null)
        {
            return (false, "Menajer veya kulüp bilgisi bulunamadı!");
        }

        // İŞ KURAL: Bakiye Kontrolü
        if (user.Balance < player.MarketValue)
        {
            return (false, $"Yetersiz bakiye! Gerekli: {player.MarketValue:N0} Coin, Mevcut: {user.Balance:N0} Coin.");
        }

        // İŞ KURAL: Maksimum Kadro Sınırı Kontrolü (Maksimum 28 Oyuncu)
        var currentSquadCount = (await _playerRepository.GetAllAsync(p => p.TeamId == user.ManagedTeam.Id)).Count;
        if (currentSquadCount >= 28)
        {
            return (false, "Transfer başarısız! Kadronuzda maksimum sınır olan 28 oyuncu bulunuyor.");
        }

        user.Balance -= player.MarketValue;     
        player.TeamId = user.ManagedTeam.Id;  
        await _playerRepository.SaveChangesAsync();

        return (true, $"{player.FirstName} {player.LastName} başarıyla transfer edildi! Kulübümüze hayırlı olsun.");
    }
}