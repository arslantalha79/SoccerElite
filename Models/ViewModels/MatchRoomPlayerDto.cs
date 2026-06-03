using SoccerElite.Entities.Enums;

namespace SoccerElite.Models.ViewModels;

public class MatchRoomPlayerDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int OverallRating { get; set; }
    public Position Position { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
}