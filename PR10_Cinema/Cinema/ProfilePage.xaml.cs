using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;

namespace Cinema
{
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();

            var user = App.CurrentUser;
            LoginText.Text = "Логин: " + user.Login;
            NameText.Text = "Имя: " + user.Name;
            EmailText.Text = "Почта: " + user.Email;

            // Все билеты пользователя
            using (var db = new CinemaContext())
            {
                TicketsGrid.ItemsSource = db.Tickets
                    .Include(t => t.Session).ThenInclude(s => s.Movie)
                    .Include(t => t.Session).ThenInclude(s => s.Hall)
                    .Where(t => t.UserId == user.Id)
                    .ToList();
            }
        }
    }
}
