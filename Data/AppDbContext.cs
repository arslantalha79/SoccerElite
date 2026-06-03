using Microsoft.EntityFrameworkCore;
using SoccerElite.Entities.Concrete;

namespace SoccerElite.Data; 

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Team> Teams { get; set; }
    public DbSet<Player> Players { get; set; }
    public DbSet<League> Leagues { get; set; }
    public DbSet<LeagueStanding> LeagueStandings { get; set; }
    public DbSet<Fixture> Fixtures { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // User - Team İlişkisi (Bire-Bir)
        modelBuilder.Entity<User>()
            .HasOne(u => u.ManagedTeam)
            .WithOne(t => t.User)
            .HasForeignKey<Team>(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Team - Player İlişkisi (Bire-Çok)
        modelBuilder.Entity<Player>()
            .HasOne(p => p.Team)
            .WithMany(t => t.Players) 
            .HasForeignKey(p => p.TeamId)
            .OnDelete(DeleteBehavior.SetNull); 


        modelBuilder.Entity<LeagueStanding>()
            .HasOne(ls => ls.Team)
            .WithMany() 
            .HasForeignKey(ls => ls.TeamId)
            .OnDelete(DeleteBehavior.Restrict); 
        
        // LeagueStanding - League İlişkisi
        modelBuilder.Entity<LeagueStanding>()
            .HasOne(ls => ls.League)
            .WithMany(l => l.Standings)
            .HasForeignKey(ls => ls.LeagueId)
            .OnDelete(DeleteBehavior.Cascade); 


        modelBuilder.Entity<Fixture>()
            .HasOne(f => f.HomeTeam)
            .WithMany()
            .HasForeignKey(f => f.HomeTeamId)
            .OnDelete(DeleteBehavior.Restrict); 

        modelBuilder.Entity<Fixture>()
            .HasOne(f => f.AwayTeam)
            .WithMany()
            .HasForeignKey(f => f.AwayTeamId)
            .OnDelete(DeleteBehavior.Restrict);

        base.OnModelCreating(modelBuilder);
    }
}