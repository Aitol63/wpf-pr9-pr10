using System.Windows;
using System.Windows.Controls;

namespace Roguelike.Pages
{
    public partial class GameOverPage : Page
    {
        public GameOverPage(int floor)
        {
            InitializeComponent();
            FloorText.Text = "Вы дошли до этажа " + floor;
        }

        private void Restart_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GamePage());   // новая игра с первого этажа
        }
    }
}
