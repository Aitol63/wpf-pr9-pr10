using System.Windows;
using System.Windows.Controls;
using BeautySalon.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon
{
    public partial class ManagerProductsPage : Page
    {
        public ManagerProductsPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new BeautyContext())
            {
                ProductsGrid.ItemsSource = db.Products.Include(p => p.ProductType).Include(p => p.Manufacturer).OrderBy(p => p.Name).ToList();
            }
        }

        private Product Selected()
        {
            var selected = ProductsGrid.SelectedItem as Product;
            if (selected == null)
            {
                MessageBox.Show("Выберите товар в списке");
            }
            return selected;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var window = new ProductEditWindow(0);
            window.ShowDialog();
            LoadData();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var selected = Selected();
            if (selected == null) return;

            var window = new ProductEditWindow(selected.Id);
            window.ShowDialog();
            LoadData();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var selected = Selected();
            if (selected == null) return;

            var answer = MessageBox.Show("Удалить товар «" + selected.Name + "»?", "Подтверждение", MessageBoxButton.YesNo);
            if (answer != MessageBoxResult.Yes) return;

            using (var db = new BeautyContext())
            {
                db.CartItems.RemoveRange(db.CartItems.Where(c => c.ProductId == selected.Id));
                db.Products.Remove(db.Products.Find(selected.Id));
                db.SaveChanges();
            }
            LoadData();
        }

        private void Freeze_Click(object sender, RoutedEventArgs e)
        {
            var selected = Selected();
            if (selected == null) return;

            using (var db = new BeautyContext())
            {
                var product = db.Products.Find(selected.Id);
                product.IsFrozen = !product.IsFrozen;
                db.SaveChanges();
            }
            LoadData();
        }

        private void Discount_Click(object sender, RoutedEventArgs e)
        {
            var selected = Selected();
            if (selected == null) return;

            var window = new InputWindow("Скидка в процентах (0 - убрать скидку)", selected.Discount.ToString());
            if (window.ShowDialog() != true) return;

            int discount;
            if (!int.TryParse(window.Result, out discount) || discount < 0 || discount > 90)
            {
                MessageBox.Show("Скидка: целое число от 0 до 90");
                return;
            }

            using (var db = new BeautyContext())
            {
                db.Products.Find(selected.Id).Discount = discount;
                db.SaveChanges();
            }
            LoadData();
        }
    }
}
