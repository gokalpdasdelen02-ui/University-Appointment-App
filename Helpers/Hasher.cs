using System.Security.Cryptography;
using System.Text;

namespace RandevuSistemi.Web.Helpers
{
    public static class Hasher
    {
        public static string Do(string rawData)
        {
            if (string.IsNullOrEmpty(rawData)) return "";

            using (SHA256 sha256Hash = SHA256.Create())
            {
                // Veriyi bayt dizisine çevir ve hashle
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                // Baytları string'e (hex) çevir
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}