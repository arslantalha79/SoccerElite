using SoccerElite.Business.Abstract;
using SoccerElite.Data.Repositories.Abstract;
using SoccerElite.Entities.Enums;
using SoccerElite.Models.DTOs;

namespace SoccerElite.Business.Concrete;

public class TeamManager : ITeamService
{
    private readonly ITeamRepository _teamRepository;
    private readonly IUserRepository _userRepository;

    public TeamManager(ITeamRepository teamRepository, IUserRepository userRepository)
    {
        _teamRepository = teamRepository;
        _userRepository = userRepository;
    }

    public async Task<TeamSquadDto?> GetTeamSquadAsync(string username)
    {
        var user = await _userRepository.GetAsync(u => u.Username == username);
        if (user == null) return null;

        var team = await _teamRepository.GetTeamWithPlayersByUserIdAsync(user.Id);
        if (team == null) return null;

        return new TeamSquadDto
        {
            TeamId = team.Id,
            TeamName = team.Name,
            ColorHex = team.ColorHex,
            Formation = team.Formation,
            TacticalStyle = team.TacticalStyle,
            PlayMentality = team.PlayMentality,
            TeamRating = team.TeamRating,
            Players = team.Players.Select(p => new PlayerMarketDto
            {
                Id = p.Id,
                FullName = $"{p.FirstName} {p.LastName}",
                PlayerPosition = p.PlayerPosition,
                OverallRating = p.OverallRating,
                ImageUrl = p.ImageUrl,
                IsFirstEleven = p.IsFirstEleven,

                Pace = p.Pace,
                Shooting = p.Shooting,
                Passing = p.Passing,
                Dribbling = p.Dribbling,
                Defending = p.Defending,
                Physical = p.Physical
            }).ToList()
        };
    }

    public async Task<(bool IsSuccess, string Message, int NewRating, decimal NewValue)> UpgradePlayerAsync(string username, int playerId)
    {
        var user = await _userRepository.GetAsync(u => u.Username == username);
        if (user == null) return (false, "Kullanıcı bulunamadı.", 0, 0);

        // Takımı ve içindeki oyuncuları çek (ID ile değil, UserId ile takımını bulmalıyız ki başkasının adamını geliştirmesin)
        var team = await _teamRepository.GetTeamWithPlayersByUserIdAsync(user.Id);
        if (team == null) return (false, "Takım bulunamadı.", 0, 0);

        // Geliştirilmek istenen oyuncu bu takımda mı?
        var player = team.Players.FirstOrDefault(p => p.Id == playerId);
        if (player == null) return (false, "Bu oyuncu takımınızda değil!", 0, 0);

        // KURAL: 99 Sınırı
        if (player.OverallRating >= 99) return (false, "Bu oyuncu maksimum potansiyeline (99 OVR) ulaştı!", player.OverallRating, player.MarketValue);

        // KURAL: Maliyet Hesaplama ve Bakiye Kontrolü (Hesabımız: Reyting x 15)
        decimal upgradeCost = player.OverallRating * 15m;
        if (user.Balance < upgradeCost)
            return (false, $"Yetersiz bakiye! Geliştirme maliyeti: {upgradeCost:C0}. Mevcut: {user.Balance:C0}", player.OverallRating, player.MarketValue);

        // 3. İŞLEM: Parayı Düş ve Oyuncuyu Geliştir
        user.Balance -= upgradeCost;
        player.OverallRating += 1;
        
        //oyuncuya ait özellikleri de +1 liyoruz        
        player.Pace = Math.Min(99, player.Pace + 1);
        player.Shooting = Math.Min(99, player.Shooting + 1);
        player.Passing = Math.Min(99, player.Passing + 1);
        player.Dribbling = Math.Min(99, player.Dribbling + 1);
        player.Defending = Math.Min(99, player.Defending + 1);
        player.Physical = Math.Min(99, player.Physical + 1);
        player.MarketValue *= 1.05m;

        await _teamRepository.SaveChangesAsync();
        //takım reytingi güncelleme
        await RecalculateTeamRatingAsync(team.Id);

        return (true, $"{player.FirstName} başarıyla geliştirildi! Kasadan {upgradeCost:C0} düşüldü.", player.OverallRating, player.MarketValue);
    }

    //Takımın taktiklerini ve dizilişlerini kaydediyoruz.
    public async Task<(bool IsSuccess, int NewRating, string Message)> SaveTacticsAsync(string username, List<int> starterPlayerIds, Formation formation, TacticalStyle tacticalStyle, PlayMentality playMentality)
    {
        //18.45 ve 19.00 saatleri arasında kadrolar açıklanacağı için kadro taktiği değiştirilemez.
        var currentTime = DateTime.Now;
        if (currentTime.Hour == 18 && currentTime.Minute >= 45 && currentTime.Minute <= 59)
        {
            return (false, 0, "Kritik Saat! 18:45 ile 19:00 arasında kadrolar açıklanır ve değişiklik yapılamaz.");
        }

        var user = await _userRepository.GetAsync(u => u.Username == username);
        if (user == null) return (false, 0, "Kullanıcı bulunamadı.");

        var team = await _teamRepository.GetTeamWithPlayersByUserIdAsync(user.Id); 
        if (team == null) return (false, 0, "Takım bulunamadı.");

        if (starterPlayerIds.Count > 11) 
            return (false, 0, "İlk 11'de maksimum 11 oyuncu olabilir!");

        team.Formation = formation;
        team.TacticalStyle = tacticalStyle;
        team.PlayMentality = playMentality;

        foreach (var player in team.Players)
        {
            player.IsFirstEleven = starterPlayerIds.Contains(player.Id);
        }

        await _teamRepository.SaveChangesAsync();
        int updatedRating = await RecalculateTeamRatingAsync(team.Id);

        return (true, updatedRating, "Taktikler ve kadro başarıyla kaydedildi!");
    }

    //Takım reyting hesaplama metodu
    public async Task<int> RecalculateTeamRatingAsync(int teamId)
    {
        var team = await _teamRepository.GetTeamWithPlayersByIdAsync(teamId);
        if (team == null) return 0;

        var players = team.Players.ToList();

        if (!players.Any()) return 0;

        //ilk 11 ve yedekleri ayırıyoruz.
        var starters = players.Where(p => p.IsFirstEleven).ToList();
        var bench = players.Where(p => !p.IsFirstEleven).ToList();

        double starterAvg = starters.Any() ? starters.Average(p => p.OverallRating) : 0;
        double benchAvg = bench.Any() ? bench.Average(p => p.OverallRating) : 0;

        // %85 İlk 11, %15 Yedek Kadro Derinliği formülü (Gemini'den yardım alındı)
        double calculatedRating = (starterAvg * 0.85) + (benchAvg * 0.15);

        int tacticBonus = starters.Count == 11 ? 2 : 0;
        int finalRating = (int)Math.Round(calculatedRating) + tacticBonus;

        // Eğer sonuç 99'u geçerse 99'a sabitle, 0'dan küçükse 0 yap
        finalRating = Math.Clamp(finalRating, 0, 99);

        team.TeamRating = finalRating;
        await _teamRepository.SaveChangesAsync();
        return finalRating;
    }
}