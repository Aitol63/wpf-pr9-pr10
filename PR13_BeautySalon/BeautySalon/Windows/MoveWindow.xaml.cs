using System.Windows;
using BeautySalon.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon
{
    public partial class MoveWindow : Window
    {
        private int appointmentId;

        public MoveWindow(int appointmentId)
        {
            InitializeComponent();
            this.appointmentId = appointmentId;

            using (var db = new BeautyContext())
            {
                var a = db.Appointments.Include(x => x.Client).Include(x => x.Master).First(x => x.Id == appointmentId);
                InfoText.Text = "Запись: " + a.ClientName + ", " + a.FullDateText + ". Выберите новое время мастера " + a.MasterName;

                SlotsList.ItemsSource = db.Appointments
                    .Where(x => x.MasterId == a.MasterId && x.Status == "Свободна" && x.Date > DateTime.Now)
                    .OrderBy(x => x.Date)
                    .ToList();
            }
        }

        private void Move_Click(object sender, RoutedEventArgs e)
        {
            var newSlot = SlotsList.SelectedItem as Appointment;
            if (newSlot == null)
            {
                MessageBox.Show("Выберите новое время");
                return;
            }

            using (var db = new BeautyContext())
            {
                var old = db.Appointments.Find(appointmentId);
                var target = db.Appointments.Find(newSlot.Id);

                target.ClientId = old.ClientId;
                target.ServiceTypeId = old.ServiceTypeId;
                target.PaymentMethod = old.PaymentMethod;
                target.Comment = old.Comment;
                target.Status = "Записан";

                old.ClientId = null;
                old.ServiceTypeId = null;
                old.PaymentMethod = null;
                old.Comment = null;
                old.Status = "Свободна";
                db.SaveChanges();
            }

            MessageBox.Show("Запись перенесена");
            DialogResult = true;
        }
    }
}
