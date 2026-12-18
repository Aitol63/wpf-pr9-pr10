using System.Windows;
using System.Windows.Controls;

namespace BeautySalon
{
    public partial class ManagerPage : Page
    {
        public ManagerPage()
        {
            InitializeComponent();
            ListFrame.Navigate(new ManagerAppointmentsPage());
        }

        private void Appointments_Click(object sender, RoutedEventArgs e)
        {
            ListFrame.Navigate(new ManagerAppointmentsPage());
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            ListFrame.Navigate(new ManagerOrdersPage());
        }

        private void Products_Click(object sender, RoutedEventArgs e)
        {
            ListFrame.Navigate(new ManagerProductsPage());
        }

        private void Manufacturers_Click(object sender, RoutedEventArgs e)
        {
            ListFrame.Navigate(new ManagerManufacturersPage());
        }

        private void Types_Click(object sender, RoutedEventArgs e)
        {
            ListFrame.Navigate(new ManagerTypesPage());
        }

        private void Services_Click(object sender, RoutedEventArgs e)
        {
            ListFrame.Navigate(new ManagerServicesPage());
        }
    }
}
