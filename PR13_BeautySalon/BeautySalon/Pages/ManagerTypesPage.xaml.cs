using System.Windows;
using System.Windows.Controls;
using BeautySalon.Models;

namespace BeautySalon
{
    public partial class ManagerTypesPage : Page
    {
        public ManagerTypesPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new BeautyContext())
            {
                TypesGrid.ItemsSource = db.ProductTypes.OrderBy(t => t.Id).ToList();
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var window = new InputWindow("Название типа товара", "");
            if (window.ShowDialog() != true) return;

            using (var db = new BeautyContext())
            {
                db.ProductTypes.Add(new ProductType { Name = window.Result });
                db.SaveChanges();
            }
            LoadData();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var selected = TypesGrid.SelectedItem as ProductType;
            if (selected == null)
            {
                MessageBox.Show("Выберите тип в списке");
                return;
            }

            var window = new InputWindow("Название типа товара", selected.Name);
            if (window.ShowDialog() != true) return;

            using (var db = new BeautyContext())
            {
                db.ProductTypes.Find(selected.Id).Name = window.Result;
                db.SaveChanges();
            }
            LoadData();
        }
    }
}
