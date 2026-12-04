using System.Windows;
using System.Windows.Controls;

namespace Cinema
{
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            // Проверка полей
            if (LoginBox.Text == "" || NameBox.Text == "" || EmailBox.Text == "" || PasswordBox.Password == "")
            {
                MessageBox.Show("Заполните все поля");
                return;
            }
            if (!EmailBox.Text.Contains("@"))
            {
                MessageBox.Show("Неправильная почта");
                return;
            }
            if (PasswordBox.Password.Length < 4)
            {
                MessageBox.Show("Пароль должен быть не короче 4 символов");
                return;
            }

            using (var db = new CinemaContext())
            {
                if (db.Users.Any(u => u.Login == LoginBox.Text))
                {
                    MessageBox.Show("Такой логин уже занят");
                    return;
                }

                var user = new User();
                user.Login = LoginBox.Text;
                user.Name = NameBox.Text;
                user.Email = EmailBox.Text;
                user.Password = User.Hash(PasswordBox.Password);
                db.Users.Add(user);
                db.SaveChanges();

                App.CurrentUser = user;
            }

            MessageBox.Show("Регистрация прошла успешно!");
            ((MainWindow)Application.Current.MainWindow).UpdateMenu();
            NavigationService.Navigate(new MainPage());
        }
    }
}
