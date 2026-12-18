using System.Windows;
using System.Windows.Controls;
using BeautySalon.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon
{
    public partial class ManagerAppointmentsPage : Page
    {
        public ManagerAppointmentsPage()
        {
            InitializeComponent();
            StatusBox.ItemsSource = new string[] { "Все", "Свободна", "Записан", "Выполнена", "Отменена" };
            StatusBox.SelectedIndex = 2;
        }

        private void LoadData()
        {
            if (StatusBox.SelectedItem == null)
            {
                return;
            }
            string status = StatusBox.SelectedItem.ToString();

            using (var db = new BeautyContext())
            {
                var list = db.Appointments
                    .Include(a => a.Master).Include(a => a.Client).Include(a => a.ServiceType)
                    .OrderBy(a => a.Date)
                    .ToList();

                if (status != "Все")
                {
                    list = list.Where(a => a.Status == status).ToList();
                }
                AppointmentsGrid.ItemsSource = list;
            }
        }

        private void StatusBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadData();
        }

        private void Book_Click(object sender, RoutedEventArgs e)
        {
            var selected = AppointmentsGrid.SelectedItem as Appointment;
            if (selected == null || selected.Status != "Свободна")
            {
                MessageBox.Show("Выберите свободное время (показать: «Свободна»)");
                return;
            }

            var window = new BookClientWindow(selected.Id);
            window.ShowDialog();
            LoadData();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            var selected = AppointmentsGrid.SelectedItem as Appointment;
            if (selected == null || selected.Status != "Записан")
            {
                MessageBox.Show("Выберите запись со статусом «Записан»");
                return;
            }

            var answer = MessageBox.Show("Отменить запись клиента " + selected.ClientName + "?", "Подтверждение", MessageBoxButton.YesNo);
            if (answer != MessageBoxResult.Yes)
            {
                return;
            }

            using (var db = new BeautyContext())
            {
                var a = db.Appointments.Find(selected.Id);
                a.Status = "Отменена";
                db.Appointments.Add(new Appointment { MasterId = a.MasterId, Date = a.Date, Status = "Свободна" });
                db.SaveChanges();
            }
            LoadData();
        }

        private void Move_Click(object sender, RoutedEventArgs e)
        {
            var selected = AppointmentsGrid.SelectedItem as Appointment;
            if (selected == null || selected.Status != "Записан")
            {
                MessageBox.Show("Выберите запись со статусом «Записан»");
                return;
            }

            var window = new MoveWindow(selected.Id);
            window.ShowDialog();
            LoadData();
        }
    }
}
