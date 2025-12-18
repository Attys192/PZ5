using System.Security.Cryptography;
using System.Text;

namespace PZ5.Helpers
{
    public static class PasswordHelper
    {
        public static string Hash(string password)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);
                return System.Convert.ToBase64String(hash);
            }
        }
    }
}
