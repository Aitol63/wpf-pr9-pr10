using System.Windows;
using System.Windows.Controls;
using BeautySalon.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon
{
    public partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();

            using (var db = new BeautyContext())
            {
                ServicesList.ItemsSource = db.ServiceTypes.OrderBy(s => s.Name).ToList();
            }
            LoadMasters();
        }

        private void LoadMasters()
        {
            var service = ServicesList.SelectedItem as ServiceType;

            using (var db = new BeautyContext())
            {
                var masters = db.Users
                    .Include(u => u.MasterServices).ThenInclude(m => m.ServiceType)
                    .Where(u => u.Role.Name == "Мастер" && !u.IsFrozen)
                    .OrderBy(u => u.FullName)
                    .ToList();

                if (service != null)
                {
                    masters = masters.Where(m => m.MasterServices.Any(ms => ms.ServiceTypeId == service.Id)).ToList();
                }

                MastersList.ItemsSource = masters;
            }
        }

        private void ServicesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MastersList != null)
            {
                LoadMasters();
            }
        }

        private void ShowRecords_Click(object sender, RoutedEventArgs e)
        {
            var service = ServicesList.SelectedItem as ServiceType;
            var master = MastersList.SelectedItem as User;

            if (service == null)
            {
                MessageBox.Show("Выберите услугу");
                return;
            }
            if (master == null)
            {
                MessageBox.Show("Выберите мастера");
                return;
            }

            int masterId = master.Id;
            int serviceId = service.Id;
            App.MainWin.Open(() => new RecordsPage(masterId, serviceId));
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            ServicesList.SelectedItem = null;
            LoadMasters();
        }

        private void Products_Click(object sender, RoutedEventArgs e)
        {
            App.MainWin.Open(() => new ProductsPage());
        }
    }
}
