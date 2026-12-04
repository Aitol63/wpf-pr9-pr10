using System.Security.Cryptography;
using System.Text;

namespace Cinema
{
    // Пользователь (аккаунт)
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }   // хранится не сам пароль, а его хэш
        public string Name { get; set; }
        public string Email { get; set; }

        // Превращает пароль в хэш, чтобы не хранить его открытым текстом
        public static string Hash(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }
    }
}
