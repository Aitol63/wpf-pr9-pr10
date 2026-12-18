using System.Windows;
using System.Windows.Controls;
using BeautySalon.Models;

namespace BeautySalon
{
    public partial class MainWindow : Window
    {
        private List<Func<Page>> history = new List<Func<Page>>();
        private Func<Page> current;

        public MainWindow()
        {
            InitializeComponent();
            App.MainWin = this;

            try
            {
                using (var db = new BeautyContext())
                {
                    db.Database.EnsureCreated();
                    DataSeeder.Run(db);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось подключиться к SQL Server:\n" + ex.Message);
            }

            UpdateMenu();
            GoHome();
        }

        public void Open(Func<Page> page)
        {
            if (current != null)
            {
                history.Add(current);
            }
            current = page;
            MainFrame.Navigate(page());
        }

        public void GoBack()
        {
            if (history.Count == 0)
            {
                return;
            }
            current = history[history.Count - 1];
            history.RemoveAt(history.Count - 1);
            MainFrame.Navigate(current());
        }

        public void GoHome()
        {
            history.Clear();
            current = null;
            Open(() => new MainPage());
        }

        public void UpdateMenu()
        {
            var user = App.CurrentUser;
            string role = user == null ? "" : user.RoleName;

            LoginButton.Visibility = user == null ? Visibility.Visible : Visibility.Collapsed;
            RegisterButton.Visibility = user == null ? Visibility.Visible : Visibility.Collapsed;
            LogoutButton.Visibility = user == null ? Visibility.Collapsed : Visibility.Visible;
            AccountButton.Visibility = role == "Клиент" ? Visibility.Visible : Visibility.Collapsed;
            MasterButton.Visibility = role == "Мастер" ? Visibility.Visible : Visibility.Collapsed;
            ManagerButton.Visibility = role == "Менеджер" ? Visibility.Visible : Visibility.Collapsed;
            AdminButton.Visibility = role == "Администратор" ? Visibility.Visible : Visibility.Collapsed;
            UserText.Text = user == null ? "" : user.FullName + " (" + role + ")";
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            GoBack();
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            GoHome();
        }

        private void Products_Click(object sender, RoutedEventArgs e)
        {
            Open(() => new ProductsPage());
        }

        private void Cart_Click(object sender, RoutedEventArgs e)
        {
            if (App.CurrentUser == null)
            {
                MessageBox.Show("Корзина доступна только после входа в аккаунт");
                Open(() => new LoginPage());
                return;
            }
            Open(() => new CartPage());
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            Open(() => new LoginPage());
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            Open(() => new RegisterPage());
        }

        private void Account_Click(object sender, RoutedEventArgs e)
        {
            Open(() => new AccountPage());
        }

        private void Master_Click(object sender, RoutedEventArgs e)
        {
            Open(() => new MasterPage());
        }

        private void Manager_Click(object sender, RoutedEventArgs e)
        {
            Open(() => new ManagerPage());
        }

        private void Admin_Click(object sender, RoutedEventArgs e)
        {
            Open(() => new AdminPage());
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            UpdateMenu();
            GoHome();
        }
    }
}
