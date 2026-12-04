using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.EntityFrameworkCore;

namespace Cinema
{
    public partial class SessionPage : Page
    {
        private int sessionId;
        private Button selectedButton;   // выбранное место
        private int selectedRow;
        private int selectedSeat;

        public SessionPage(int id)
        {
            InitializeComponent();
            sessionId = id;

            using (var db = new CinemaContext())
            {
                var session = db.Sessions.Include(s => s.Movie).Include(s => s.Hall).First(s => s.Id == sessionId);
                InfoText.Text = session.Movie.Title + " | " + session.Date.ToString("dd.MM.yyyy HH:mm") + " | " + session.Hall.Name;

                // Занятые места этого сеанса
                var tickets = db.Tickets.Where(t => t.SessionId == sessionId).ToList();

                SeatsGrid.Columns = session.Hall.Seats;

                // Создаём кнопку для каждого места
                for (int row = 1; row <= session.Hall.Rows; row++)
                {
                    for (int seat = 1; seat <= session.Hall.Seats; seat++)
                    {
                        var button = new Button();
                        button.Content = row + "-" + seat;
                        button.Width = 45;
                        button.Height = 30;
                        button.Margin = new Thickness(2);
                        button.Tag = new int[] { row, seat };
                        button.Click += Seat_Click;

                        bool isTaken = tickets.Any(t => t.Row == row && t.Seat == seat);
                        if (isTaken)
                        {
                            button.IsEnabled = false;
                            button.Background = Brushes.Gray;
                        }

                        SeatsGrid.Children.Add(button);
                    }
                }
            }
        }

        // Нажали на место
        private void Seat_Click(object sender, RoutedEventArgs e)
        {
            // Снимаем выделение с прошлого места
            if (selectedButton != null)
            {
                selectedButton.ClearValue(Button.BackgroundProperty);
            }

            selectedButton = (Button)sender;
            selectedButton.Background = Brushes.LightGreen;

            int[] place = (int[])selectedButton.Tag;
            selectedRow = place[0];
            selectedSeat = place[1];
            SelectedText.Text = "Выбрано: ряд " + selectedRow + ", место " + selectedSeat;
        }

        // Скрыть или показать занятые места
        private void HideCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            foreach (Button button in SeatsGrid.Children)
            {
                if (!button.IsEnabled)
                {
                    if (HideCheckBox.IsChecked == true)
                        button.Visibility = Visibility.Hidden;
                    else
                        button.Visibility = Visibility.Visible;
                }
            }
        }

        private void Buy_Click(object sender, RoutedEventArgs e)
        {
            if (selectedButton == null)
            {
                MessageBox.Show("Выберите место");
                return;
            }
            NavigationService.Navigate(new TicketPage(sessionId, selectedRow, selectedSeat));
        }
    }
}
