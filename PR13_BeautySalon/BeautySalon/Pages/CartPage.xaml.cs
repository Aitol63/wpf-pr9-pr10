using System.Windows;
using System.Windows.Controls;
using BeautySalon.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon
{
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            LoadCart();
        }

        private void LoadCart()
        {
            using (var db = new BeautyContext())
            {
                var items = db.CartItems.Include(c => c.Product).Where(c => c.UserId == App.CurrentUser.Id).OrderBy(c => c.Id).ToList();
                CartList.ItemsSource = items;
                TotalText.Text = "Итого: " + items.Sum(i => i.Sum).ToString("0") + " руб.";
            }
        }

        private void Plus_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            using (var db = new BeautyContext())
            {
                var item = db.CartItems.Find(id);
                item.Count++;
                db.SaveChanges();
            }
            LoadCart();
        }

        private void Minus_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            using (var db = new BeautyContext())
            {
                var item = db.CartItems.Find(id);
                item.Count--;
                if (item.Count <= 0)
                {
                    db.CartItems.Remove(item);
                }
                db.SaveChanges();
            }
            LoadCart();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            using (var db = new BeautyContext())
            {
                db.CartItems.Remove(db.CartItems.Find(id));
                db.SaveChanges();
            }
            LoadCart();
        }

        private void Order_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new BeautyContext())
            {
                if (!db.CartItems.Any(c => c.UserId == App.CurrentUser.Id))
                {
                    MessageBox.Show("Корзина пустая");
                    return;
                }
            }

            var window = new OrderWindow();
            window.ShowDialog();
            LoadCart();
        }
    }
}
