using System.Windows;

namespace Shop
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            try
            {
                using (var db = new ShopContext())
                {
                    // Создаём базу данных, если её ещё нет
                    db.Database.EnsureCreated();

                    // Добавляем товары, если их ещё нет
                    if (!db.Products.Any())
                    {
                        db.Products.Add(new Product { Name = "Наушники", Price = 2990, ImagePath = "/Images/headphones.png" });
                        db.Products.Add(new Product { Name = "Смартфон", Price = 19990, ImagePath = "/Images/smartphone.png" });
                        db.Products.Add(new Product { Name = "Ноутбук", Price = 54990, ImagePath = "/Images/laptop.png" });
                        db.Products.Add(new Product { Name = "Часы", Price = 4990, ImagePath = "/Images/watch.png" });
                        db.Products.Add(new Product { Name = "Фотоаппарат", Price = 32990, ImagePath = "/Images/camera.png" });
                        db.Products.Add(new Product { Name = "Клавиатура", Price = 1990, ImagePath = "/Images/keyboard.png" });
                        db.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось подключиться к SQL Server:\n" + ex.Message);
            }

            MainFrame.Navigate(new ProductsPage());
        }

        private void Products_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProductsPage());
        }

        private void Cart_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CartPage());
        }
    }
}
