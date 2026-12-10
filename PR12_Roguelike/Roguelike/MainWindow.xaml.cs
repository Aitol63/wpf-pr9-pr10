using System.Windows;
using Roguelike.Pages;

namespace Roguelike
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new MenuPage());
        }
    }
}
