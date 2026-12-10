using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace YemekSiparis.Data.Security
{
    public static class PasswordHasher
    {
        private const int Iterations = 100_000;

        public static string Hash(string parola)
        {
            var salt = RandomNumberGenerator.GetBytes(16);
            var hash = Rfc2898DeriveBytes.Pbkdf2(parola, salt, Iterations, HashAlgorithmName.SHA256, 32);
            return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        public static bool Verify(string parola, string saklanan)
        {
            var parcalar = saklanan.Split('.');
            if (parcalar.Length != 2) return false;
            var salt = Convert.FromBase64String(parcalar[0]);
            var beklenen = Convert.FromBase64String(parcalar[1]);
            var hash = Rfc2898DeriveBytes.Pbkdf2(parola, salt, Iterations, HashAlgorithmName.SHA256, beklenen.Length);
            return CryptographicOperations.FixedTimeEquals(hash, beklenen);
        }
    }
}
