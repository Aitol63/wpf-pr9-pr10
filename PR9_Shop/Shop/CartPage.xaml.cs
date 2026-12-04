using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;

namespace Shop
{
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            LoadCart();
        }

        // Загрузка корзины из базы
        private void LoadCart()
        {
            using (var db = new ShopContext())
            {
                var items = db.CartItems.Include(c => c.Product).ToList();
                CartGrid.ItemsSource = items;
                TotalText.Text = "Итого: " + items.Sum(i => i.Sum).ToString("0") + " руб.";
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var selected = CartGrid.SelectedItem as CartItem;
            if (selected == null)
            {
                MessageBox.Show("Выберите товар в списке");
                return;
            }

            using (var db = new ShopContext())
            {
                var item = db.CartItems.Find(selected.Id);
                db.CartItems.Remove(item);
                db.SaveChanges();
            }
            LoadCart();
        }

        private void Order_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new ShopContext())
            {
                if (!db.CartItems.Any())
                {
                    MessageBox.Show("Корзина пустая");
                    return;
                }
            }
            NavigationService.Navigate(new OrderPage());
        }
    }
}
