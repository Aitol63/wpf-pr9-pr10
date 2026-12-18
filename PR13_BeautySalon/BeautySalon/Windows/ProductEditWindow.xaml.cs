using System.Windows;
using BeautySalon.Models;

namespace BeautySalon
{
    public partial class ProductEditWindow : Window
    {
        private int productId;

        public ProductEditWindow(int productId)
        {
            InitializeComponent();
            this.productId = productId;

            using (var db = new BeautyContext())
            {
                TypeBox.ItemsSource = db.ProductTypes.OrderBy(t => t.Name).ToList();
                ManufacturerBox.ItemsSource = db.Manufacturers.OrderBy(m => m.Name).ToList();
                ImageBox.ItemsSource = new string[] { "lipstick", "polish", "cream", "soap", "sponge", "mirror", "perfume", "mask" };

                if (productId == 0)
                {
                    Title = "Новый товар";
                    DiscountBox.Text = "0";
                    RatingBox.Text = "4";
                    TypeBox.SelectedIndex = 0;
                    ManufacturerBox.SelectedIndex = 0;
                    ImageBox.SelectedIndex = 0;
                }
                else
                {
                    var product = db.Products.Find(productId);
                    NameBox.Text = product.Name;
                    DescriptionBox.Text = product.Description;
                    PriceBox.Text = product.Price.ToString("0");
                    DiscountBox.Text = product.Discount.ToString();
                    RatingBox.Text = product.Rating.ToString();
                    TypeBox.SelectedIndex = ((List<ProductType>)TypeBox.ItemsSource).FindIndex(t => t.Id == product.ProductTypeId);
                    ManufacturerBox.SelectedIndex = ((List<Manufacturer>)ManufacturerBox.ItemsSource).FindIndex(m => m.Id == product.ManufacturerId);
                    string image = product.ImagePath.Replace("/Images/", "").Replace(".png", "");
                    ImageBox.SelectedItem = image;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            decimal price;
            int discount;
            double rating;

            if (NameBox.Text.Trim() == "")
            {
                MessageBox.Show("Введите название");
                return;
            }
            if (!decimal.TryParse(PriceBox.Text, out price) || price <= 0)
            {
                MessageBox.Show("Цена должна быть числом больше нуля");
                return;
            }
            if (!int.TryParse(DiscountBox.Text, out discount) || discount < 0 || discount > 90)
            {
                MessageBox.Show("Скидка: целое число от 0 до 90");
                return;
            }
            if (!double.TryParse(RatingBox.Text.Replace('.', ','), out rating) || rating < 0 || rating > 5)
            {
                MessageBox.Show("Оценка: число от 0 до 5");
                return;
            }

            using (var db = new BeautyContext())
            {
                Product product;
                if (productId == 0)
                {
                    product = new Product();
                    db.Products.Add(product);
                }
                else
                {
                    product = db.Products.Find(productId);
                }

                product.Name = NameBox.Text.Trim();
                product.Description = DescriptionBox.Text;
                product.Price = price;
                product.Discount = discount;
                product.Rating = rating;
                product.ProductTypeId = ((ProductType)TypeBox.SelectedItem).Id;
                product.ManufacturerId = ((Manufacturer)ManufacturerBox.SelectedItem).Id;
                product.ImagePath = "/Images/" + ImageBox.SelectedItem.ToString() + ".png";
                db.SaveChanges();
            }

            DialogResult = true;
        }
    }
}
