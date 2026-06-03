using System.ComponentModel.DataAnnotations;

namespace SoccerElite.Models.DTOs;

public class UserRegisterDto
{
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-20 karakter arasında olmalıdır.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [MinLength(8, ErrorMessage = "Şifre en az 8 karakter olmalıdır.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
    [Compare("Password", ErrorMessage = "Şifreler birbiriyle uyuşmuyor.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adınız zorunludur.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyadınız zorunludur.")]
    public string LastName { get; set; } = string.Empty;

    [Range(18, 99, ErrorMessage = "Menajer olabilmek için en az 18 yaşında olmalısınız.")]
    public int Age { get; set; }

    [Required(ErrorMessage = "Tuttuğunuz takımı belirtiniz.")]
    public string SupportedTeam { get; set; } = string.Empty;

    // --- Takım Oluşturma Alanları ---
    [Required(ErrorMessage = "Kuracağınız takımın adı zorunludur.")]
    [StringLength(30, ErrorMessage = "Takım adı en fazla 30 karakter olabilir.")]
    public string TeamName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Takım rengi zorunludur.")]
    [RegularExpression("^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$", ErrorMessage = "Lütfen geçerli bir Hexadecimal renk kodu giriniz (Örn: #FF5733).")]
    public string TeamColorHex { get; set; } = string.Empty;
}