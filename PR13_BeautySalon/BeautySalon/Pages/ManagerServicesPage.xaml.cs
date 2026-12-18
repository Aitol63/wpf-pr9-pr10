using System.Windows;
using System.Windows.Controls;
using BeautySalon.Models;

namespace BeautySalon
{
    public partial class ManagerServicesPage : Page
    {
        public ManagerServicesPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new BeautyContext())
            {
                ServicesGrid.ItemsSource = db.ServiceTypes.OrderBy(s => s.Id).ToList();
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var nameWindow = new InputWindow("Название услуги", "");
            if (nameWindow.ShowDialog() != true) return;

            var priceWindow = new InputWindow("Цена услуги (руб.)", "");
            if (priceWindow.ShowDialog() != true) return;

            decimal price;
            if (!decimal.TryParse(priceWindow.Result, out price) || price <= 0)
            {
                MessageBox.Show("Цена должна быть числом больше нуля");
                return;
            }

            using (var db = new BeautyContext())
            {
                db.ServiceTypes.Add(new ServiceType { Name = nameWindow.Result, Price = price });
                db.SaveChanges();
            }
            LoadData();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var selected = ServicesGrid.SelectedItem as ServiceType;
            if (selected == null)
            {
                MessageBox.Show("Выберите услугу в списке");
                return;
            }

            var nameWindow = new InputWindow("Название услуги", selected.Name);
            if (nameWindow.ShowDialog() != true) return;

            var priceWindow = new InputWindow("Цена услуги (руб.)", selected.Price.ToString("0"));
            if (priceWindow.ShowDialog() != true) return;

            decimal price;
            if (!decimal.TryParse(priceWindow.Result, out price) || price <= 0)
            {
                MessageBox.Show("Цена должна быть числом больше нуля");
                return;
            }

            using (var db = new BeautyContext())
            {
                var service = db.ServiceTypes.Find(selected.Id);
                service.Name = nameWindow.Result;
                service.Price = price;
                db.SaveChanges();
            }
            LoadData();
        }
    }
}
