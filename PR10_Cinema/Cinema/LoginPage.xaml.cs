using System.Windows;
using System.Windows.Controls;

namespace Cinema
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string hash = User.Hash(PasswordBox.Password);

            using (var db = new CinemaContext())
            {
                var user = db.Users.FirstOrDefault(u => u.Login == LoginBox.Text && u.Password == hash);
                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль");
                    return;
                }

                App.CurrentUser = user;
            }

            ((MainWindow)Application.Current.MainWindow).UpdateMenu();
            NavigationService.Navigate(new MainPage());
        }
    }
}
