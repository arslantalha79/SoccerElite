using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SoccerElite.Business.Abstract;

namespace SoccerElite.BackgroundServices;

public class MatchSimulationService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<MatchSimulationService> _logger;

    public MatchSimulationService(IServiceProvider serviceProvider, ILogger<MatchSimulationService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Hakem Servisi (Arka Plan) çalışmaya başladı...");

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTime.Now;

            //Saat 19.00 olduğu an maçlar oynatılır
            if (now.Hour == 19 && now.Minute == 0 && now.Second < 10)
            {
                _logger.LogInformation("SAAT 19:00! MAÇLAR OYNANIYOR...");

                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var leagueService = scope.ServiceProvider.GetRequiredService<ILeagueService>();
                        
                        //Aktif olan liglerdeki tüm maçları oynatmak için businessa istek atıyoruz.
                        await leagueService.PlayAllActiveLeaguesAsync();
                    }
                    
                    _logger.LogInformation("Tüm maçlar başarıyla oynatıldı ve skorlar kaydedildi.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Maç simülasyonu sırasında bir hata meydana geldi!");
                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
            else
            {
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }
}