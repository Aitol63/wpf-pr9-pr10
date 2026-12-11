using System.Windows;
using System.Windows.Controls;

namespace Shop
{
    public partial class ProductsPage : Page
    {
        public ProductsPage()
        {
            InitializeComponent();

            // Загружаем товары из базы
            using (var db = new ShopContext())
            {
                ProductsList.ItemsSource = db.Products.ToList();
            }
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            int productId = (int)((Button)sender).Tag;

            using (var db = new ShopContext())
            {
                // Если товар уже в корзине — увеличиваем количество
                var item = db.CartItems.FirstOrDefault(c => c.ProductId == productId);
                if (item == null)
                {
                    db.CartItems.Add(new CartItem { ProductId = productId, Count = 1 });
                }
                else
                {
                    item.Count++;
                }
                db.SaveChanges();
            }

            MessageBox.Show("Товар добавлен в корзину");
        }
    }
}
