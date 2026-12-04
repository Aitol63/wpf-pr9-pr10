namespace Shop
{
    // Товар в корзине
    public class CartItem
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int Count { get; set; }

        // Сумма за позицию (в базе не хранится)
        public decimal Sum => Product.Price * Count;
    }
}
