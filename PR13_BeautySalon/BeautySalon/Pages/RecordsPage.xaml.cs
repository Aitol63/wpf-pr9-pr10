using System.Windows;
using System.Windows.Controls;
using BeautySalon.Models;

namespace BeautySalon
{
    public partial class RecordsPage : Page
    {
        private int masterId;
        private int serviceId;

        public RecordsPage(int masterId, int serviceId)
        {
            InitializeComponent();
            this.masterId = masterId;
            this.serviceId = serviceId;

            using (var db = new BeautyContext())
            {
                var master = db.Users.Find(masterId);
                var service = db.ServiceTypes.Find(serviceId);
                InfoText.Text = service.Name + " (" + service.PriceText + "), мастер " + master.FullName;
            }
            LoadSlots();
        }

        private void LoadSlots()
        {
            using (var db = new BeautyContext())
            {
                var slots = db.Appointments
                    .Where(a => a.MasterId == masterId && a.Status == "Свободна" && a.Date > DateTime.Now)
                    .OrderBy(a => a.Date)
                    .ToList();

                if (DatePick.SelectedDate != null)
                {
                    DateTime day = DatePick.SelectedDate.Value.Date;
                    slots = slots.Where(a => a.Date.Date == day).ToList();
                }

                SlotsGrid.ItemsSource = slots;
            }
        }

        private void DatePick_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadSlots();
        }

        private void AllDates_Click(object sender, RoutedEventArgs e)
        {
            DatePick.SelectedDate = null;
            LoadSlots();
        }

        private void Sign_Click(object sender, RoutedEventArgs e)
        {
            if (App.CurrentUser == null)
            {
                MessageBox.Show("Чтобы записаться, войдите в аккаунт");
                App.MainWin.Open(() => new LoginPage());
                return;
            }

            int slotId = (int)((Button)sender).Tag;
            int service = serviceId;
            App.MainWin.Open(() => new AppointmentPage(slotId, service));
        }
    }
}
