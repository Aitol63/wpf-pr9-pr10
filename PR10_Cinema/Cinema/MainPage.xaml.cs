using System.Windows;
using System.Windows.Controls;

namespace Cinema
{
    public partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
            SortBox.SelectedIndex = 0;   // по умолчанию сортировка по названию
            LoadMovies();
        }

        // Загрузка фильмов из базы с поиском и сортировкой
        private void LoadMovies()
        {
            using (var db = new CinemaContext())
            {
                var movies = db.Movies.ToList();

                // Поиск по названию
                string text = SearchBox.Text.ToLower();
                if (text != "")
                {
                    movies = movies.Where(m => m.Title.ToLower().Contains(text)).ToList();
                }

                // Сортировка
                if (SortBox.SelectedIndex == 0)
                {
                    movies = movies.OrderBy(m => m.Title).ToList();
                }
                else
                {
                    movies = movies.OrderByDescending(m => m.Rating).ToList();
                }

                MoviesGrid.ItemsSource = movies;
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadMovies();
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MoviesGrid != null)   // во время загрузки страницы список ещё не создан
            {
                LoadMovies();
            }
        }

        private void Details_Click(object sender, RoutedEventArgs e)
        {
            int movieId = (int)((Button)sender).Tag;
            NavigationService.Navigate(new MoviePage(movieId));
        }
    }
}
