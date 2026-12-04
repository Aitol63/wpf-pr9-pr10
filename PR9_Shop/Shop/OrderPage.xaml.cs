using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;

namespace Shop
{
    public partial class OrderPage : Page
    {
        public OrderPage()
        {
            InitializeComponent();

            using (var db = new ShopContext())
            {
                var items = db.CartItems.Include(c => c.Product).ToList();
                ItemsGrid.ItemsSource = items;
                TotalText.Text = "Общая цена: " + items.Sum(i => i.Sum).ToString("0") + " руб.";
            }
        }

        private void MakeOrder_Click(object sender, RoutedEventArgs e)
        {
            // Проверка полей
            if (FullNameBox.Text == "" || EmailBox.Text == "" || AddressBox.Text == "")
            {
                MessageBox.Show("Заполните все поля");
                return;
            }
            if (!EmailBox.Text.Contains("@"))
            {
                MessageBox.Show("Неправильная почта");
                return;
            }

            using (var db = new ShopContext())
            {
                var cart = db.CartItems.Include(c => c.Product).ToList();

                // Сохраняем заказ
                var order = new Order();
                order.FullName = FullNameBox.Text;
                order.Email = EmailBox.Text;
                order.Address = AddressBox.Text;
                order.Total = cart.Sum(i => i.Sum);
                order.Date = DateTime.Now;
                db.Orders.Add(order);
                db.SaveChanges();

                // Сохраняем товары заказа
                foreach (var item in cart)
                {
                    db.OrderItems.Add(new OrderItem
                    {
                        OrderId = order.Id,
                        ProductName = item.Product.Name,
                        Price = item.Product.Price,
                        Count = item.Count
                    });
                }

                // Очищаем корзину
                db.CartItems.RemoveRange(cart);
                db.SaveChanges();

                MessageBox.Show("Заказ №" + order.Id + " оформлен!");
            }

            NavigationService.Navigate(new ProductsPage());
        }
    }
}
