using System.Security.Cryptography;
using System.Text;

namespace SoccerElite.Helpers;

public static class HashingHelper
{
    //şifreyi ham halinden --> hashlenmiş hale getiriyoruz.
    public static void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
    {
        // HMACSHA512 sınıfı her new'lendiğinde otomatik olarak rastgele bir Key (Salt) üretir.
        using (var hmac = new HMACSHA512())
        {
            passwordSalt = hmac.Key;
            // Şifreyi byte dizisine çevirip hashliyoruz.
            passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        }
    }

    //giriş yaparken şifre doğrulama
    public static bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
    {
        // Veritabanındaki Salt değerini vererek algoritmayı aynı anahtarla başlatıyoruz.
        using (var hmac = new HMACSHA512(passwordSalt))
        {
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            
            // Üretilen hash ile veritabanındaki hash'i byte byte karşılaştırıyoruz.
            for (int i = 0; i < computedHash.Length; i++)
            {
                if (computedHash[i] != passwordHash[i])
                {
                    return false; // Şifre yanlış
                }
            }
            return true; // Şifre doğru
        }
    }
}