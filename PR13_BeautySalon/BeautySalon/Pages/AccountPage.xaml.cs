using System.Windows.Controls;
using BeautySalon.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon
{
    public partial class AccountPage : Page
    {
        public AccountPage()
        {
            InitializeComponent();

            var user = App.CurrentUser;
            InfoText.Text = user.FullName + ", телефон " + user.Phone;

            using (var db = new BeautyContext())
            {
                AppointmentsGrid.ItemsSource = db.Appointments
                    .Include(a => a.Master).Include(a => a.ServiceType)
                    .Where(a => a.ClientId == user.Id)
                    .OrderByDescending(a => a.Date)
                    .ToList();

                OrdersGrid.ItemsSource = db.Orders
                    .Include(o => o.Items)
                    .Where(o => o.UserId == user.Id)
                    .OrderByDescending(o => o.Date)
                    .ToList();
            }
        }
    }
}
