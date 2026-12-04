using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.EntityFrameworkCore;

namespace Cinema
{
    public partial class MoviePage : Page
    {
        public MoviePage(int movieId)
        {
            InitializeComponent();

            using (var db = new CinemaContext())
            {
                var movie = db.Movies.Find(movieId);

                MovieImage.Source = new BitmapImage(new Uri("pack://application:,,," + movie.ImagePath));
                TitleText.Text = movie.Title;
                RatingText.Text = "Рейтинг: " + movie.Rating;
                GenresText.Text = "Жанры: " + movie.Genres;
                DescriptionText.Text = movie.Description;

                // Только будущие сеансы этого фильма
                SessionsList.ItemsSource = db.Sessions
                    .Include(s => s.Hall)
                    .Where(s => s.MovieId == movieId && s.Date > DateTime.Now)
                    .OrderBy(s => s.Date)
                    .ToList();
            }
        }

        private void Select_Click(object sender, RoutedEventArgs e)
        {
            // Без входа выбрать место нельзя
            if (App.CurrentUser == null)
            {
                MessageBox.Show("Сначала войдите или зарегистрируйтесь");
                NavigationService.Navigate(new LoginPage());
                return;
            }

            int sessionId = (int)((Button)sender).Tag;
            NavigationService.Navigate(new SessionPage(sessionId));
        }
    }
}
