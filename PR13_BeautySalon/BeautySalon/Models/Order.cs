using System.ComponentModel.DataAnnotations.Schema;

namespace BeautySalon.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public DateTime Date { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        public string DateText
        {
            get { return Date.ToString("dd.MM.yyyy HH:mm"); }
        }

        public string DeliveryText
        {
            get { return DeliveryDate.ToString("dd.MM.yyyy"); }
        }

        public string TotalText
        {
            get { return Total.ToString("0") + " руб."; }
        }

        public string UserName
        {
            get { return User == null ? "" : User.FullName; }
        }

        public string ItemsText
        {
            get { return string.Join(", ", Items.Select(i => i.ProductName + " x" + i.Count)); }
        }
    }
}
