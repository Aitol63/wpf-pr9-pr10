using System.Security.Cryptography;
using System.Text;

namespace BeautySalon.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public int RoleId { get; set; }
        public Role Role { get; set; }
        public bool IsFrozen { get; set; }
        public List<MasterService> MasterServices { get; set; } = new List<MasterService>();

        public string RoleName
        {
            get { return Role == null ? "" : Role.Name; }
        }

        public string StatusText
        {
            get { return IsFrozen ? "Заморожен" : "Активен"; }
        }

        public string ServicesText
        {
            get { return string.Join(", ", MasterServices.Where(m => m.ServiceType != null).Select(m => m.ServiceType.Name)); }
        }

        public override string ToString()
        {
            return FullName;
        }

        public static string Hash(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }
    }
}
