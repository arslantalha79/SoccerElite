using Microsoft.EntityFrameworkCore;
using SoccerElite.Business.Abstract;
using SoccerElite.Data.Repositories.Abstract;
using SoccerElite.Data.Repositories.Concrete;
using SoccerElite.Entities.Concrete;
using SoccerElite.Entities.Enums;
using SoccerElite.Models.DTOs;

namespace SoccerElite.Business.Concrete;

public class LeagueManager : ILeagueService
{
    private readonly ILeagueRepository _leagueRepository;
    private readonly ILeagueStandingRepository _leagueStandingRepository;
    private readonly IFixtureRepository _fixtureRepository;
    private readonly ITeamRepository _teamRepository;
    private readonly IUserRepository _userRepository;

    public LeagueManager(
        ILeagueRepository leagueRepository, 
        ILeagueStandingRepository leagueStandingRepository, 
        IFixtureRepository fixtureRepository,
        ITeamRepository teamRepository,
        IUserRepository userRepository)
    {
        _teamRepository = teamRepository;
        _leagueRepository = leagueRepository;
        _leagueStandingRepository = leagueStandingRepository;
        _fixtureRepository = fixtureRepository;
        _userRepository = userRepository;
    }

    public async Task<(bool IsSuccess, string Message, string InviteCode)> CreateLeagueAsync(string username, string leagueName)
    {
        var user = await _userRepository.GetAsync(u => u.Username == username);
        if (user == null) return (false, "Kullanıcı bulunamadı.", string.Empty);

        var team = await _teamRepository.GetAsync(t => t.UserId == user.Id);
        if (team == null) return (false, "Lig kurmak için önce bir takımınız olmalı!", string.Empty);

        // KURAL: Bakiye Kontrolü (Lig kurmak : 500 Coin)
        if (user.Balance < 500)
            return (false, $"Lig kurmak için 500 Coin gereklidir. Mevcut bakiye: {user.Balance:C0}", string.Empty);

        // Parayı kullanıcıddan düş
        user.Balance -= 500;

        // 6 Haneli Rastgele Davet Kodu Üret --> Böylece diğer kullanıcılar lige katılabilsin.
        string inviteCode = GenerateInviteCode();

        var league = new League
        {
            Name = leagueName,
            InviteCode = inviteCode,
            CreatorId = user.Id,
            IsSeasonStarted = false,
            IsSeasonFinished = false,
            CurrentWeek = 0
        };

        await _leagueRepository.AddAsync(league);
        await _leagueRepository.SaveChangesAsync(); 

        //Ligi kuran kullanıcıyı ekliyoruz. Sezonu sadece ligi kuran kişi başlatabilir.
        var standing = new LeagueStanding
        {
            LeagueId = league.Id,
            TeamId = team.Id
        };

        await _leagueStandingRepository.AddAsync(standing);
        
        // Kullanıcı bakiyesi ve lig tablosunu son kez veritabanına kaydettik.
        await _leagueStandingRepository.SaveChangesAsync();

        return (true, $"Lig başarıyla kuruldu! Hesabınızdan 500 Coin kesildi. Arkadaşlarını davet kodun: {inviteCode}", inviteCode);
    }

    //sezon başlatma
    public async Task<(bool IsSuccess, string Message)> StartSeasonAsync(string username, int leagueId)
    {
        var user = await _userRepository.GetAsync(u => u.Username == username);
        if (user == null) return (false, "Kullanıcı bulunamadı.");

        var league = await _leagueRepository.GetAsync(l => l.Id == leagueId);
        if (league == null) return (false, "Lig bulunamadı.");

        if (league.CreatorId != user.Id) 
            return (false, "Sadece ligi kuran kişi sezonu başlatabilir!");

        if (league.IsSeasonStarted) 
            return (false, "Bu ligde sezon zaten başlamış.");

        // Lige katılan takımları çek
        var standings = await _leagueStandingRepository.GetAllAsync(ls => ls.LeagueId == leagueId);
        var teams = standings.Select(ls => ls.TeamId).ToList();
        int totalTeams = teams.Count;

        // İŞ KURAL: En az 8, en fazla 16 takım ve çift sayı olmalı (Çift sayı olsun ki herkes her hafta maç oynayacak rakip bulabilsin)
        if (totalTeams < 8 || totalTeams > 16 || totalTeams % 2 != 0)
        {
            return (false, $"Sezonu başlatmak için takım sayısı çift ve 8-16 arasında olmalıdır. (Mevcut Takım: {totalTeams})");
        }

        // Fikstür algoritmamız
        int halfSeasonWeeks = totalTeams - 1;
        
        //Maçlar akşam 19.00 da oynanır
        DateTime startDate = DateTime.Today.AddDays(1).AddHours(19); 
        
        List<Fixture> fixtures = new List<Fixture>();

        for (int week = 1; week <= halfSeasonWeeks; week++)
        {
            for (int i = 0; i < totalTeams / 2; i++)
            {
                // Maç oynayan kişi tekrar aynı kişiyle maç oynamamalı (ancak ligin yarısından sonra 1 kez daha oynayabilir)
                int homeIdx = (week + i - 1) % (totalTeams - 1);
                int awayIdx = (totalTeams - 1 - i + week - 1) % (totalTeams - 1);

                if (i == 0) awayIdx = totalTeams - 1; 

                int homeId = teams[homeIdx];
                int awayId = teams[awayIdx];

                //Sezonun ilk devresi
                DateTime matchDateFirstHalf = startDate.AddDays(week - 1);
                fixtures.Add(new Fixture 
                { 
                    LeagueId = leagueId, 
                    Week = week, 
                    MatchDate = matchDateFirstHalf, 
                    HomeTeamId = homeId, 
                    AwayTeamId = awayId 
                });

                //Sezonun ikinci devresi 
                //İlk devre bittikten sonra 3 günlük devre arası tatili simülasyonunu gerçekleştiriyoruz.
                int secondHalfWeek = week + halfSeasonWeeks;
                DateTime matchDateSecondHalf = startDate.AddDays((week - 1) + halfSeasonWeeks + 3);
                
                fixtures.Add(new Fixture 
                { 
                    LeagueId = leagueId, 
                    Week = secondHalfWeek, 
                    MatchDate = matchDateSecondHalf, 
                    HomeTeamId = awayId, // Rövanş
                    AwayTeamId = homeId 
                });
            }
        }

        await _fixtureRepository.AddRangeAsync(fixtures);
        
        //ligi güncelliyoruz. Başlamış olan sezona başka kullanıcı katılamıyor.
        league.IsSeasonStarted = true;
        league.CurrentWeek = 1;
        await _leagueRepository.SaveChangesAsync();

        return (true, $"{totalTeams} takımlık {halfSeasonWeeks * 2} haftalık fikstür başarıyla oluşturuldu ve sezon başladı!");
    }

    //lige katılma -50 coin
    public async Task<(bool IsSuccess, string Message)> JoinLeagueAsync(string username, string inviteCode)
    {
        var user = await _userRepository.GetAsync(u => u.Username == username);
        if (user == null) return (false, "Kullanıcı bulunamadı.");

        var team = await _teamRepository.GetAsync(t => t.UserId == user.Id);
        if (team == null) return (false, "Lige katılmak için önce bir takımınız olmalı!");

        var league = await _leagueRepository.GetAsync(l => l.InviteCode == inviteCode);
        if (league == null) return (false, "Bu kodla eşleşen bir lig bulunamadı.");

        if (league.IsSeasonStarted) return (false, "Bu ligde sezon başlamış, katılamazsınız.");

        // Kapasite kontrolü (Maks 16)
        var currentTeamsCount = await _leagueStandingRepository.CountAsync(ls => ls.LeagueId == league.Id);
        if (currentTeamsCount >= 16) return (false, "Lig kontenjanı dolu!");

        // Zaten katılmış mı?
        var alreadyJoined = await _leagueStandingRepository.GetAsync(ls => ls.LeagueId == league.Id && ls.TeamId == team.Id);
        if (alreadyJoined != null) return (false, "Bu lige zaten katılmışsınız.");

        // Bakiye Kontrolü (50 Coin)
        if (user.Balance < 50) return (false, "Lige katılmak için 50 Coin gereklidir.");

        // İşlemleri gerçekleştir
        user.Balance -= 50;
        var newStanding = new LeagueStanding { LeagueId = league.Id, TeamId = team.Id };
        
        await _leagueStandingRepository.AddAsync(newStanding);
        await _leagueStandingRepository.SaveChangesAsync();

        return (true, $"Başarıyla '{league.Name}' ligine katıldınız!");
    }

    //Lig merkezi sayfası için --> sisteme kayıtlı tüm ligleri çeken fonksiyon
    public async Task<List<LeagueListDto>> GetAllLeaguesAsync()
    {
        var leagues = await _leagueRepository.GetAllAsync();
        var result = new List<LeagueListDto>();

        foreach (var league in leagues)
        {
            // Kaç takım katılmış?
            var count = await _leagueStandingRepository.CountAsync(ls => ls.LeagueId == league.Id);
            
            // Ligi kuran kim?
            var creator = await _userRepository.GetAsync(u => u.Id == league.CreatorId);

            result.Add(new LeagueListDto
            {
                Id = league.Id,
                Name = league.Name,
                TeamCount = count,
                IsSeasonStarted = league.IsSeasonStarted,
                InviteCode = league.InviteCode,
                CreatorName = creator?.Username ?? "Bilinmiyor"
            });
        }
        return result;
    }

    //GetById diyebiliriz --> Seçilen ligin detaylarını çektiğimiz fonksiyon
    public async Task<LeagueDashboardDto> GetLeagueDashboardAsync(int leagueId)
    {
        var league = await _leagueRepository.GetAsync(l => l.Id == leagueId);
        if (league == null) return new LeagueDashboardDto();

        var standings = await _leagueStandingRepository.GetAllAsync(ls => ls.LeagueId == leagueId);
        
        var standingDtos = new List<LeagueStandingDto>();
        foreach (var s in standings)
        {
            var team = await _teamRepository.GetAsync(t => t.Id == s.TeamId);
            standingDtos.Add(new LeagueStandingDto
            {
                TeamName = team?.Name ?? "Silinmiş Takım",
                Played = s.Played,
                Won = s.Won,
                Drawn = s.Drawn,
                Lost = s.Lost,
                GoalsFor = s.GoalsFor,
                GoalsAgainst = s.GoalsAgainst,
                GoalDifference = s.GoalsFor - s.GoalsAgainst,
                Points = s.Points
            });
        }

        var fixtures = await _fixtureRepository.GetAllAsync(f => f.LeagueId == leagueId);
        
        var fixtureDtos = new List<FixtureDto>();
        foreach (var f in fixtures)
        {
            var home = await _teamRepository.GetAsync(t => t.Id == f.HomeTeamId);
            var away = await _teamRepository.GetAsync(t => t.Id == f.AwayTeamId);
            
            fixtureDtos.Add(new FixtureDto
            {
                Week = f.Week,
                HomeTeamName = home?.Name ?? "...",
                AwayTeamName = away?.Name ?? "...",
                Score = f.IsPlayed ? $"{f.HomeScore} - {f.AwayScore}" : "Oynanmadı",
                MatchDate = f.MatchDate,
                IsPlayed = f.IsPlayed
            });
        }

        return new LeagueDashboardDto
        {
            LeagueId = league.Id,
            LeagueName = league.Name,
            CurrentWeek = league.CurrentWeek,
            IsSeasonStarted = league.IsSeasonStarted,
            Standings = standingDtos.OrderByDescending(s => s.Points).ThenByDescending(s => s.GoalDifference).ToList(),
            Fixtures = fixtureDtos.OrderBy(f => f.Week).ToList()
        };
    }

    public async Task PlayAllActiveLeaguesAsync()
    {
        // Sezonu başlamış ama henüz bitmemiş olan tüm ligleri çek
        var activeLeagues = await _leagueRepository.GetAllAsync(l => l.IsSeasonStarted && !l.IsSeasonFinished);
        
        foreach (var league in activeLeagues)
        {
            // Mevcut oynatma fonksiyonumuzu her bir lig için tetikliyoruz
            await PlayWeekAsync(league.Id);
        }
    }

    public async Task<(bool IsSuccess, string Message)> PlayWeekAsync(int leagueId)
    {
        var league = await _leagueRepository.GetAsync(l => l.Id == leagueId);
        if (league == null || !league.IsSeasonStarted) return (false, "Lig bulunamadı veya sezon başlamamış.");

        // O haftanın maçlarını takımlar ve oyuncularıyla birlikte çek
        var fixtures = await _fixtureRepository.GetQueryable()
            .Include(f => f.HomeTeam).ThenInclude(t => t.Players)
            .Include(f => f.AwayTeam).ThenInclude(t => t.Players)
            .Where(f => f.LeagueId == leagueId && f.Week == league.CurrentWeek && !f.IsPlayed)
            .ToListAsync();

        if (!fixtures.Any()) return (false, "Oynanacak maç bulunamadı.");

        foreach (var match in fixtures)
        {
            var result = SimulateMatchEngine(match.HomeTeam, match.AwayTeam);

            match.HomeScore = result.HomeGoals;
            match.AwayScore = result.AwayGoals;
            match.IsPlayed = true;
            match.IsLineupLocked = true;

            await UpdateStandings(leagueId, match);
        }

        await _fixtureRepository.SaveChangesAsync();
        
        league.CurrentWeek++;
        await _leagueRepository.SaveChangesAsync();

        return (true, $"{league.CurrentWeek - 1}. Hafta maçları oynandı! Sonuçlar puan tablosuna yansıdı.");
    }

    //Sistem lig kurulduğunda rastgele 6 haneli bir invite kod üretir.
    private string GenerateInviteCode()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, 6)
          .Select(s => s[random.Next(s.Length)]).ToArray());
    }

    // Maç sonucuna göre puan tablosunu güncelleyen yardımcı metodumuz
    private async Task UpdateStandings(int leagueId, Fixture match)
    {
        // Ev sahibi ve Deplasman takımlarının puan durumlarını getir
        var homeStanding = await _leagueStandingRepository.GetAsync(ls => ls.LeagueId == leagueId && ls.TeamId == match.HomeTeamId);
        var awayStanding = await _leagueStandingRepository.GetAsync(ls => ls.LeagueId == leagueId && ls.TeamId == match.AwayTeamId);

        if (homeStanding == null || awayStanding == null) return;

        //Tablo istatistiklerini güncelliyoruz.
        homeStanding.Played++;
        awayStanding.Played++;
        homeStanding.GoalsFor += match.HomeScore ?? 0;
        homeStanding.GoalsAgainst += match.AwayScore ?? 0;
        awayStanding.GoalsFor += match.AwayScore ?? 0;
        awayStanding.GoalsAgainst += match.HomeScore ?? 0;

        if (match.HomeScore > match.AwayScore)
        {
            homeStanding.Won++;
            homeStanding.Points += 3;
            awayStanding.Lost++;
        }
        else if (match.AwayScore > match.HomeScore)
        {
            awayStanding.Won++;
            awayStanding.Points += 3;
            homeStanding.Lost++;
        }
        else
        {
            homeStanding.Drawn++;
            homeStanding.Points += 1;
            awayStanding.Drawn++;
            awayStanding.Points += 1;
        }
    }

    private (int HomeGoals, int AwayGoals) SimulateMatchEngine(Team homeTeam, Team awayTeam)
    {
        // İŞ KURAL: (min 18 oyuncu olmalı) yoksa hükmen mağlup
        bool isHomeValid = homeTeam.Players.Count >= 18;
        bool isAwayValid = awayTeam.Players.Count >= 18;

        if (!isHomeValid && isAwayValid) return (0, 3); 
        if (isHomeValid && !isAwayValid) return (3, 0); 
        if (!isHomeValid && !isAwayValid) return (0, 0);

        double homePower = homeTeam.TeamRating + 3; // Ev sahibi bonusu
        double awayPower = awayTeam.TeamRating;

        //Matematiksel hesaplamalar
        if (homeTeam.TacticalStyle == TacticalStyle.CounterAttack && awayTeam.TacticalStyle == TacticalStyle.Possession) 
            homePower += 4;
        
        if (awayTeam.TacticalStyle == TacticalStyle.CounterAttack && homeTeam.TacticalStyle == TacticalStyle.Possession) 
            awayPower += 4;


        //Şans faktörü de ekliyoruz ki mesela 85 rating bir takım 80 rating takımı hep yenemesin.
        Random rnd = new Random();
        homePower += rnd.NextDouble() * 12;
        awayPower += rnd.NextDouble() * 12;

        int homeGoals = 0;
        int awayGoals = 0;
        
        double powerDifference = homePower - awayPower;

        // Güç farkına göre gol atma ihtimalleri
        if (powerDifference > 15) { 
            homeGoals = rnd.Next(2, 6); // Ev sahibi eziyor (2-5 gol)
            awayGoals = rnd.Next(0, 2); 
        }
        else if (powerDifference > 5) { 
            homeGoals = rnd.Next(1, 4); // Ev sahibi üstün
            awayGoals = rnd.Next(0, 2); 
        }
        else if (powerDifference < -15) { 
            homeGoals = rnd.Next(0, 2); 
            awayGoals = rnd.Next(2, 6); // Deplasman eziyor
        }
        else if (powerDifference < -5) { 
            homeGoals = rnd.Next(0, 2); 
            awayGoals = rnd.Next(1, 4); // Deplasman üstün
        }
        else { 
            // Başa baş mücadele
            homeGoals = rnd.Next(0, 3); 
            awayGoals = rnd.Next(0, 3); 
        }

        return (homeGoals, awayGoals);
    }
}