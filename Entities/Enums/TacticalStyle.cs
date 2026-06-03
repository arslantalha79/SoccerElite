using System.ComponentModel.DataAnnotations;

namespace SoccerElite.Entities.Enums;

public enum TacticalStyle
{
    [Display(Name = "Topa Sahip Olma (Tiki-Taka)")]
    Possession = 1,

    [Display(Name = "Kontra Atak")]
    CounterAttack = 2,

    [Display(Name = "Gegenpress (Şok Pres)")]
    Gegenpress = 3,

    [Display(Name = "Önde Baskı (High Press)")]
    HighPress = 4,

    [Display(Name = "Kanat Oyunu")]
    WingPlay = 5
}