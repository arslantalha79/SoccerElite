using Microsoft.AspNetCore.Authentication.Cookies; // bunu ekle
using Microsoft.EntityFrameworkCore;
using SoccerElite.Data;
using SoccerElite.Data.Repositories.Abstract;
using SoccerElite.Data.Repositories.Concrete;
using SoccerElite.Business.Concrete;
using SoccerElite.Business.Abstract;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// --- 1. Veritabanı ---
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- 2. Cookie Authentication --- BUNU EKLE
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/Login";
    });

// --- 3. DI Kayıtları (değişmedi) ---
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITeamRepository, TeamRepository>();
builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();
builder.Services.AddScoped<ILeagueRepository, LeagueRepository>();
builder.Services.AddScoped<ILeagueStandingRepository, LeagueStandingRepository>();
builder.Services.AddScoped<IFixtureRepository, FixtureRepository>();

builder.Services.AddScoped<IAuthService, AuthManager>();
builder.Services.AddScoped<IMarketService, MarketManager>();
builder.Services.AddScoped<ITeamService, TeamManager>();
builder.Services.AddScoped<ILeagueService, LeagueManager>();
builder.Services.AddScoped<IFixtureService, FixtureManager>();

// Arka Plan Görevini Sisteme Kaydet
builder.Services.AddHostedService<SoccerElite.BackgroundServices.MatchSimulationService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "SoccerElite API v1"));
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); // <-- BUNU EKLE (UseAuthorization'dan ÖNCE olmalı)
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}")
    .WithStaticAssets();

app.Run();