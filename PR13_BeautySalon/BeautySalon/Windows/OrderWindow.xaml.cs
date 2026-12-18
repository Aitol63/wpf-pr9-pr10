using System.Windows;
using BeautySalon.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon
{
    public partial class OrderWindow : Window
    {
        public OrderWindow()
        {
            InitializeComponent();

            DeliveryPick.DisplayDateStart = DateTime.Today;
            DeliveryPick.DisplayDateEnd = DateTime.Today.AddDays(7);
            DeliveryPick.SelectedDate = DateTime.Today.AddDays(1);

            PaymentBox.ItemsSource = new string[] { "Наличными", "Картой", "Переводом" };
            PaymentBox.SelectedIndex = 0;

            using (var db = new BeautyContext())
            {
                var items = db.CartItems.Include(c => c.Product).Where(c => c.UserId == App.CurrentUser.Id).ToList();
                TotalText.Text = "Сумма заказа: " + items.Sum(i => i.Sum).ToString("0") + " руб.";
            }
        }

        private void Order_Click(object sender, RoutedEventArgs e)
        {
            if (DeliveryPick.SelectedDate == null)
            {
                MessageBox.Show("Выберите день получения");
                return;
            }

            DateTime day = DeliveryPick.SelectedDate.Value.Date;
            if (day < DateTime.Today || day > DateTime.Today.AddDays(7))
            {
                MessageBox.Show("День получения: от сегодня и не более 7 дней");
                return;
            }

            using (var db = new BeautyContext())
            {
                var cart = db.CartItems.Include(c => c.Product).Where(c => c.UserId == App.CurrentUser.Id).ToList();

                var order = new Order();
                order.UserId = App.CurrentUser.Id;
                order.Date = DateTime.Now;
                order.DeliveryDate = day;
                order.PaymentMethod = PaymentBox.SelectedItem.ToString();
                order.Status = "Оформлен";
                order.Total = cart.Sum(c => c.Sum);
                db.Orders.Add(order);
                db.SaveChanges();

                foreach (var item in cart)
                {
                    db.OrderItems.Add(new OrderItem
                    {
                        OrderId = order.Id,
                        ProductName = item.Product.Name,
                        Price = item.Product.FinalPrice,
                        Count = item.Count
                    });
                }

                db.CartItems.RemoveRange(cart);
                db.SaveChanges();

                MessageBox.Show("Заказ №" + order.Id + " оформлен!");
            }

            Close();
        }
    }
}
