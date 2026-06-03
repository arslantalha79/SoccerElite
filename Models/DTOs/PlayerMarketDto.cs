using SoccerElite.Entities.Enums;

namespace SoccerElite.Models.DTOs;

public class PlayerMarketDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int Age { get; set; }
    public Position PlayerPosition { get; set; } 
    public int OverallRating { get; set; }
    public decimal MarketValue { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public int Pace { get; set; }
    public int Shooting { get; set; }
    public int Passing { get; set; }
    public int Dribbling { get; set; }
    public int Defending { get; set; }
    public int Physical { get; set; }
    public bool IsFirstEleven { get; set; }
}