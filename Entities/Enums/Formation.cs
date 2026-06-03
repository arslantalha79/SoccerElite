using System.ComponentModel.DataAnnotations;

namespace SoccerElite.Entities.Enums;

public enum Formation
{
    [Display(Name = "4-4-2")]
    FourFourTwo = 1,

    [Display(Name = "4-3-3")]
    FourThreeThree = 2,

    [Display(Name = "4-2-3-1")]
    FourTwoThreeOne = 3,

    [Display(Name = "3-5-2")]
    ThreeFiveTwo = 4,

    [Display(Name = "5-3-2")]
    FiveThreeTwo = 5
}