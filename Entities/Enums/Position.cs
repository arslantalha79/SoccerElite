using System.ComponentModel.DataAnnotations;

namespace SoccerElite.Entities.Enums;

public enum Position
{
    [Display(Name = "Kaleci (GK)")]
    Goalkeeper = 1,

    [Display(Name = "Stoper (CB)")]
    CenterBack = 2,

    [Display(Name = "Sağ Bek (RB)")]
    RightBack = 3,

    [Display(Name = "Sol Bek (LB)")]
    LeftBack = 4,

    [Display(Name = "Defansif Orta Saha (CDM)")]
    DefensiveMidfielder = 5,

    [Display(Name = "Merkez Orta Saha (CM)")]
    CentralMidfielder = 6,

    [Display(Name = "Ofansif Orta Saha (CAM)")]
    AttackingMidfielder = 7,

    [Display(Name = "Sağ Kanat (RW)")]
    RightWing = 8,

    [Display(Name = "Sol Kanat (LW)")]
    LeftWing = 9,

    [Display(Name = "Santrfor (ST)")]
    Striker = 10
}