namespace BeautySalon.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int Count { get; set; }

        public decimal Sum
        {
            get { return Product.FinalPrice * Count; }
        }

        public string SumText
        {
            get { return Sum.ToString("0") + " руб."; }
        }
    }
}
