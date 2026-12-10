using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Roguelike.Logic;
using Roguelike.Models;

namespace Roguelike.Pages
{
    // Страница только показывает игру и передаёт нажатия кнопок в класс Game
    public partial class GamePage : Page
    {
        private Game game;

        public GamePage()
        {
            InitializeComponent();
            game = new Game();
            LogList.ItemsSource = game.Log.Messages;
            Refresh();
        }

        // Обновить всё на экране по текущему состоянию игры
        private void Refresh()
        {
            if (game.IsOver)
            {
                NavigationService.Navigate(new GameOverPage(game.Floor));
                return;
            }

            var player = game.Player;

            // Панель персонажа
            FloorText.Text = "Этаж: " + game.Floor;
            HpBar.Maximum = player.MaxHp;
            HpBar.Value = player.Hp;
            HpText.Text = player.Hp + " / " + player.MaxHp;
            FrozenText.Visibility = player.IsFrozen ? Visibility.Visible : Visibility.Collapsed;

            // Инвентарь
            WeaponImage.Source = LoadImage(player.Weapon.ImagePath);
            WeaponText.Text = player.Weapon.Description;
            ArmorImage.Source = LoadImage(player.Armor.ImagePath);
            ArmorText.Text = player.Armor.Description;

            // Комната: враги, сундук или пусто
            var aliveEnemies = game.Enemies.Where(e => e.IsAlive).ToList();
            EnemiesList.ItemsSource = aliveEnemies;
            EnemiesList.Visibility = game.InBattle ? Visibility.Visible : Visibility.Collapsed;

            if (game.FoundItem != null)
            {
                ChestPanel.Visibility = Visibility.Visible;
                NewItemImage.Source = LoadImage(game.FoundItem.ImagePath);
                NewItemText.Text = game.FoundItem.Description;

                // Показываем то, что сейчас надето того же вида
                Item current = player.Armor;
                if (game.FoundItem is Weapon)
                {
                    current = player.Weapon;
                }
                CurrentItemImage.Source = LoadImage(current.ImagePath);
                CurrentItemText.Text = current.Description;
            }
            else
            {
                ChestPanel.Visibility = Visibility.Collapsed;
            }

            EmptyText.Visibility = !game.InBattle && game.FoundItem == null ? Visibility.Visible : Visibility.Collapsed;

            // Кнопки
            AttackButton.IsEnabled = game.InBattle;
            DefendButton.IsEnabled = game.InBattle;
            NextButton.IsEnabled = game.CanGoNext;

            // Прокрутить журнал вниз
            if (LogList.Items.Count > 0)
            {
                LogList.ScrollIntoView(LogList.Items[LogList.Items.Count - 1]);
            }
        }

        private BitmapImage LoadImage(string path)
        {
            return new BitmapImage(new Uri("pack://application:,,," + path));
        }

        private void Attack_Click(object sender, RoutedEventArgs e)
        {
            var target = EnemiesList.SelectedItem as Enemy;   // выбранный враг (или первый живой)
            game.Attack(target);
            Refresh();
        }

        private void Defend_Click(object sender, RoutedEventArgs e)
        {
            game.Defend();
            Refresh();
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            game.NextFloor();
            Refresh();
        }

        private void Take_Click(object sender, RoutedEventArgs e)
        {
            game.TakeItem();
            Refresh();
        }

        private void Drop_Click(object sender, RoutedEventArgs e)
        {
            game.DropItem();
            Refresh();
        }
    }
}
