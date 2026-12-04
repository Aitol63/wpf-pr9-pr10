using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;

namespace Cinema
{
    public partial class TicketPage : Page
    {
        private int sessionId;
        private int row;
        private int seat;
        private decimal price;

        public TicketPage(int sessionId, int row, int seat)
        {
            InitializeComponent();
            this.sessionId = sessionId;
            this.row = row;
            this.seat = seat;

            using (var db = new CinemaContext())
            {
                var session = db.Sessions.Include(s => s.Movie).Include(s => s.Hall).First(s => s.Id == sessionId);
                price = session.Price;

                MovieText.Text = "Фильм: " + session.Movie.Title;
                HallText.Text = "Зал: " + session.Hall.Name;
                DateText.Text = "Дата: " + session.Date.ToString("dd.MM.yyyy");
                TimeText.Text = "Время: " + session.Date.ToString("HH:mm");
                SeatText.Text = "Место: ряд " + row + ", место " + seat;
                PriceText.Text = "Цена: " + price.ToString("0") + " руб.";
            }
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new CinemaContext())
            {
                // Проверяем, что место ещё свободно
                if (db.Tickets.Any(t => t.SessionId == sessionId && t.Row == row && t.Seat == seat))
                {
                    MessageBox.Show("Это место уже занято");
                    return;
                }

                var ticket = new Ticket();
                ticket.SessionId = sessionId;
                ticket.UserId = App.CurrentUser.Id;
                ticket.Row = row;
                ticket.Seat = seat;
                ticket.Price = price;
                db.Tickets.Add(ticket);
                db.SaveChanges();
            }

            MessageBox.Show("Билет оформлен!");
            NavigationService.Navigate(new MainPage());   // возврат на главную
        }
    }
}
