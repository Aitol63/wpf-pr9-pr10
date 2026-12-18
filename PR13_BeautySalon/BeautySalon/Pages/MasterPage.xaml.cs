using System.Windows;
using System.Windows.Controls;
using BeautySalon.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon
{
    public partial class MasterPage : Page
    {
        public MasterPage()
        {
            InitializeComponent();
            int masterId = App.CurrentUser.Id;

            using (var db = new BeautyContext())
            {
                AppointmentsGrid.ItemsSource = db.Appointments
                    .Include(a => a.ServiceType)
                    .Where(a => a.MasterId == masterId && a.Status != "Свободна" && a.Status != "Отменена")
                    .OrderBy(a => a.Date)
                    .ToList();

                var services = db.ServiceTypes.OrderBy(s => s.Name).ToList();
                ServicesBox.ItemsSource = services;

                var myIds = db.MasterServices.Where(m => m.MasterId == masterId).Select(m => m.ServiceTypeId).ToList();
                foreach (var service in services)
                {
                    if (myIds.Contains(service.Id))
                    {
                        ServicesBox.SelectedItems.Add(service);
                    }
                }
            }
        }

        private void Details_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            App.MainWin.Open(() => new RecordDetailsPage(id));
        }

        private void SaveServices_Click(object sender, RoutedEventArgs e)
        {
            if (ServicesBox.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одну услугу");
                return;
            }

            int masterId = App.CurrentUser.Id;
            using (var db = new BeautyContext())
            {
                db.MasterServices.RemoveRange(db.MasterServices.Where(m => m.MasterId == masterId));
                foreach (ServiceType service in ServicesBox.SelectedItems)
                {
                    db.MasterServices.Add(new MasterService { MasterId = masterId, ServiceTypeId = service.Id });
                }
                db.SaveChanges();
            }

            MessageBox.Show("Список услуг сохранён");
        }
    }
}
