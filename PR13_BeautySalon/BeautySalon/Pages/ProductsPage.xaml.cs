using System.Windows;
using System.Windows.Controls;
using BeautySalon.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon
{
    public partial class ProductsPage : Page
    {
        private List<Product> allProducts;

        public ProductsPage()
        {
            InitializeComponent();

            using (var db = new BeautyContext())
            {
                allProducts = db.Products
                    .Include(p => p.ProductType).Include(p => p.Manufacturer)
                    .Where(p => !p.IsFrozen)
                    .OrderBy(p => p.Name)
                    .ToList();

                var types = db.ProductTypes.OrderBy(t => t.Name).ToList();
                types.Insert(0, new ProductType { Id = 0, Name = "Все типы" });
                TypeBox.ItemsSource = types;
                TypeBox.SelectedIndex = 0;

                var manufacturers = db.Manufacturers.OrderBy(m => m.Name).ToList();
                manufacturers.Insert(0, new Manufacturer { Id = 0, Name = "Все производители" });
                ManufacturerBox.ItemsSource = manufacturers;
                ManufacturerBox.SelectedIndex = 0;
            }

            SortBox.ItemsSource = new string[] { "Без сортировки", "Оценка: по убыванию", "Оценка: по возрастанию" };
            SortBox.SelectedIndex = 0;
        }

        private void ShowProducts()
        {
            if (allProducts == null || SortBox.SelectedItem == null || TypeBox.SelectedItem == null || ManufacturerBox.SelectedItem == null)
            {
                return;
            }

            var products = allProducts;

            var type = (ProductType)TypeBox.SelectedItem;
            if (type.Id != 0)
            {
                products = products.Where(p => p.ProductTypeId == type.Id).ToList();
            }

            var manufacturer = (Manufacturer)ManufacturerBox.SelectedItem;
            if (manufacturer.Id != 0)
            {
                products = products.Where(p => p.ManufacturerId == manufacturer.Id).ToList();
            }

            string text = SearchBox.Text.ToLower();
            if (text != "")
            {
                products = products.Where(p => p.Name.ToLower().Contains(text)).ToList();
            }

            if (SortBox.SelectedIndex == 1)
            {
                products = products.OrderByDescending(p => p.Rating).ToList();
            }
            else if (SortBox.SelectedIndex == 2)
            {
                products = products.OrderBy(p => p.Rating).ToList();
            }

            ProductsList.ItemsSource = products;
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            ShowProducts();
        }

        private void Details_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            var window = new ProductWindow(id);
            window.Show();
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            App.AddToCart(id);
        }

        private void Cart_Click(object sender, RoutedEventArgs e)
        {
            if (App.CurrentUser == null)
            {
                MessageBox.Show("Корзина доступна только после входа в аккаунт");
                App.MainWin.Open(() => new LoginPage());
                return;
            }
            App.MainWin.Open(() => new CartPage());
        }
    }
}
