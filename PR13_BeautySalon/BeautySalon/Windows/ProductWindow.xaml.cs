using System.Windows;
using BeautySalon.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon
{
    public partial class ProductWindow : Window
    {
        private int productId;

        public ProductWindow(int productId)
        {
            InitializeComponent();
            this.productId = productId;

            using (var db = new BeautyContext())
            {
                var product = db.Products.Include(p => p.ProductType).Include(p => p.Manufacturer).First(p => p.Id == productId);

                ProductImage.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri("pack://application:,,," + product.ImagePath));
                NameText.Text = product.Name;
                TypeText.Text = "Тип: " + product.TypeName;
                ManufacturerText.Text = "Производитель: " + product.ManufacturerName;
                RatingText.Text = "Оценка: " + product.Rating;
                PriceText.Text = "Цена: " + product.FinalPriceText;
                DiscountText.Text = product.DiscountText;
                DescriptionText.Text = product.Description;
            }
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            App.AddToCart(productId);
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
