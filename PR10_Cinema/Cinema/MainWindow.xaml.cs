using System.Windows;

namespace Cinema
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            try
            {
                CreateDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось подключиться к SQL Server:\n" + ex.Message);
            }

            UpdateMenu();
            MainFrame.Navigate(new MainPage());
        }

        // Создание базы и начальных данных
        private void CreateDatabase()
        {
            using (var db = new CinemaContext())
            {
                db.Database.EnsureCreated();

                if (!db.Movies.Any())
                {
                    db.Movies.Add(new Movie { Title = "Звёздный рубеж", Description = "Экипаж корабля летит к краю галактики на загадочный сигнал.", Rating = 8.4, StartDate = new DateTime(2026, 11, 20), AgeLimit = "12+", Genres = "Фантастика, Приключения", ImagePath = "/Images/star_frontier.png" });
                    db.Movies.Add(new Movie { Title = "Тайна старого маяка", Description = "Журналистка расследует исчезновение смотрителя маяка.", Rating = 7.6, StartDate = new DateTime(2026, 11, 25), AgeLimit = "16+", Genres = "Детектив, Триллер", ImagePath = "/Images/lighthouse.png" });
                    db.Movies.Add(new Movie { Title = "Кот в большом городе", Description = "Домашний кот потерялся в большом городе и ищет дорогу домой.", Rating = 8.1, StartDate = new DateTime(2026, 11, 15), AgeLimit = "0+", Genres = "Мультфильм, Комедия", ImagePath = "/Images/city_cat.png" });
                    db.Movies.Add(new Movie { Title = "Северный ветер", Description = "Два брата отправляются в опасный поход в горы.", Rating = 7.9, StartDate = new DateTime(2026, 12, 1), AgeLimit = "12+", Genres = "Драма, Приключения", ImagePath = "/Images/north_wind.png" });
                    db.Movies.Add(new Movie { Title = "Код доступа", Description = "Программист за одну ночь должен остановить взлом города.", Rating = 7.2, StartDate = new DateTime(2026, 11, 28), AgeLimit = "16+", Genres = "Боевик, Триллер", ImagePath = "/Images/access_code.png" });
                    db.Movies.Add(new Movie { Title = "Драконья долина", Description = "Девочка находит яйцо дракона и спасает долину.", Rating = 8.6, StartDate = new DateTime(2026, 12, 3), AgeLimit = "6+", Genres = "Фэнтези, Приключения", ImagePath = "/Images/dragon_valley.png" });

                    db.Halls.Add(new Hall { Name = "Зал 1", Rating = 4.8, Rows = 6, Seats = 10 });
                    db.Halls.Add(new Hall { Name = "Зал 2", Rating = 4.3, Rows = 5, Seats = 8 });

                    // Пользователь "касса" — на него записаны уже проданные места
                    db.Users.Add(new User { Login = "kassa", Password = User.Hash(Guid.NewGuid().ToString()), Name = "Касса", Email = "kassa@kino.ru" });
                    db.SaveChanges();
                }

                // Если нет будущих сеансов — добавляем сеансы на 3 дня вперёд
                if (!db.Sessions.Any(s => s.Date > DateTime.Now))
                {
                    var movies = db.Movies.ToList();
                    var halls = db.Halls.ToList();
                    var kassa = db.Users.First(u => u.Login == "kassa");
                    int[] hours = { 10, 14, 18, 21 };
                    int n = 0;

                    for (int day = 0; day < 3; day++)
                    {
                        foreach (int hour in hours)
                        {
                            foreach (var hall in halls)
                            {
                                var session = new Session();
                                session.Movie = movies[n % movies.Count];
                                session.Hall = hall;
                                session.Date = DateTime.Today.AddDays(day).AddHours(hour);
                                session.Price = hour < 18 ? 300 : 450;
                                db.Sessions.Add(session);

                                // Несколько мест уже заняты
                                db.Tickets.Add(new Ticket { Session = session, UserId = kassa.Id, Row = 1, Seat = 1 + n % 5, Price = session.Price });
                                db.Tickets.Add(new Ticket { Session = session, UserId = kassa.Id, Row = 3, Seat = 2 + n % 4, Price = session.Price });
                                db.Tickets.Add(new Ticket { Session = session, UserId = kassa.Id, Row = 4, Seat = 5, Price = session.Price });
                                n++;
                            }
                        }
                    }
                    db.SaveChanges();
                }
            }
        }

        // Показываем нужные кнопки меню
        public void UpdateMenu()
        {
            if (App.CurrentUser == null)
            {
                LoginButton.Visibility = Visibility.Visible;
                RegisterButton.Visibility = Visibility.Visible;
                ProfileButton.Visibility = Visibility.Collapsed;
                LogoutButton.Visibility = Visibility.Collapsed;
                UserText.Text = "";
            }
            else
            {
                LoginButton.Visibility = Visibility.Collapsed;
                RegisterButton.Visibility = Visibility.Collapsed;
                ProfileButton.Visibility = Visibility.Visible;
                LogoutButton.Visibility = Visibility.Visible;
                UserText.Text = "Вы вошли как: " + App.CurrentUser.Login;
            }
        }

        private void Main_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MainPage());
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new LoginPage());
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new RegisterPage());
        }

        private void Profile_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProfilePage());
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            UpdateMenu();
            MainFrame.Navigate(new MainPage());
        }
    }
}
