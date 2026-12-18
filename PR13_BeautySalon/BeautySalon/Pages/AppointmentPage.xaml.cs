using System.Windows;
using System.Windows.Controls;
using BeautySalon.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon
{
    public partial class AppointmentPage : Page
    {
        private int slotId;
        private int serviceId;

        public AppointmentPage(int slotId, int serviceId)
        {
            InitializeComponent();
            this.slotId = slotId;
            this.serviceId = serviceId;

            PaymentBox.ItemsSource = new string[] { "Наличными", "Картой", "Переводом" };
            PaymentBox.SelectedIndex = 0;

            using (var db = new BeautyContext())
            {
                var slot = db.Appointments.Include(a => a.Master).First(a => a.Id == slotId);
                var service = db.ServiceTypes.Find(serviceId);
                ServiceText.Text = "Услуга: " + service.Name + " (" + service.PriceText + ")";
                MasterText.Text = "Мастер: " + slot.Master.FullName;
                DateText.Text = "Дата и время: " + slot.FullDateText;
            }
        }

        private void Sign_Click(object sender, RoutedEventArgs e)
        {
            var answer = MessageBox.Show("Вы точно хотите записаться?", "Подтверждение", MessageBoxButton.YesNo);
            if (answer != MessageBoxResult.Yes)
            {
                return;
            }

            using (var db = new BeautyContext())
            {
                var slot = db.Appointments.Find(slotId);
                if (slot.Status != "Свободна")
                {
                    MessageBox.Show("Это время уже занято");
                    return;
                }

                slot.ClientId = App.CurrentUser.Id;
                slot.ServiceTypeId = serviceId;
                slot.PaymentMethod = PaymentBox.SelectedItem.ToString();
                slot.Comment = CommentBox.Text;
                slot.Status = "Записан";
                db.SaveChanges();
            }

            MessageBox.Show("Вы записаны!");
            App.MainWin.GoHome();
        }
    }
}
