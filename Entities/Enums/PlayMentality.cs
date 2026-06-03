using System.ComponentModel.DataAnnotations;

namespace SoccerElite.Entities.Enums;

public enum PlayMentality
{
    [Display(Name = "Çok Defansif (Otobüs Çek)")]
    VeryDefensive = 1,

    [Display(Name = "Defansif")]
    Defensive = 2,

    [Display(Name = "Dengeli")]
    Balanced = 3,

    [Display(Name = "Ofansif")]
    Offensive = 4,

    [Display(Name = "Çok Ofansif (Topyekün Hücum)")]
    VeryOffensive = 5
}