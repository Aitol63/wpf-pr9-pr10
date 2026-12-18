using System.Windows;
using System.Windows.Controls;
using BeautySalon.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon
{
    public partial class RecordDetailsPage : Page
    {
        private int appointmentId;

        public RecordDetailsPage(int appointmentId)
        {
            InitializeComponent();
            this.appointmentId = appointmentId;

            using (var db = new BeautyContext())
            {
                var a = db.Appointments.Include(x => x.Client).Include(x => x.ServiceType).First(x => x.Id == appointmentId);

                DateText.Text = "Дата: " + a.DateText;
                TimeText.Text = "Время: " + a.TimeText;
                ClientText.Text = "Клиент: " + a.ClientName;
                PhoneText.Text = "Телефон: " + a.ClientPhone;
                ServiceText.Text = "Услуга: " + a.ServiceName;
                CommentText.Text = "Комментарий: " + a.Comment;
                StatusText.Text = "Статус: " + a.Status;
                DoneButton.Visibility = a.Status == "Записан" ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void Done_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new BeautyContext())
            {
                var a = db.Appointments.Find(appointmentId);
                a.Status = "Выполнена";
                db.SaveChanges();
            }

            MessageBox.Show("Запись завершена");
            App.MainWin.GoBack();
        }
    }
}
