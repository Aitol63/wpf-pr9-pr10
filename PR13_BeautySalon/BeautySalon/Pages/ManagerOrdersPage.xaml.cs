using System.Windows;
using System.Windows.Controls;
using BeautySalon.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon
{
    public partial class ManagerOrdersPage : Page
    {
        public ManagerOrdersPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new BeautyContext())
            {
                OrdersGrid.ItemsSource = db.Orders.Include(o => o.User).Include(o => o.Items).OrderByDescending(o => o.Date).ToList();
            }
        }

        private void Done_Click(object sender, RoutedEventArgs e)
        {
            var selected = OrdersGrid.SelectedItem as Order;
            if (selected == null || selected.Status != "Оформлен")
            {
                MessageBox.Show("Выберите заказ со статусом «Оформлен»");
                return;
            }

            using (var db = new BeautyContext())
            {
                db.Orders.Find(selected.Id).Status = "Выдан";
                db.SaveChanges();
            }
            LoadData();
        }
    }
}
