using System.Windows;
using System.Windows.Controls;
using BeautySalon.Models;

namespace BeautySalon
{
    public partial class ManagerManufacturersPage : Page
    {
        public ManagerManufacturersPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new BeautyContext())
            {
                ManufacturersGrid.ItemsSource = db.Manufacturers.OrderBy(m => m.Id).ToList();
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var window = new InputWindow("Название производителя", "");
            if (window.ShowDialog() != true) return;

            using (var db = new BeautyContext())
            {
                db.Manufacturers.Add(new Manufacturer { Name = window.Result });
                db.SaveChanges();
            }
            LoadData();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var selected = ManufacturersGrid.SelectedItem as Manufacturer;
            if (selected == null)
            {
                MessageBox.Show("Выберите производителя в списке");
                return;
            }

            var window = new InputWindow("Название производителя", selected.Name);
            if (window.ShowDialog() != true) return;

            using (var db = new BeautyContext())
            {
                db.Manufacturers.Find(selected.Id).Name = window.Result;
                db.SaveChanges();
            }
            LoadData();
        }
    }
}
