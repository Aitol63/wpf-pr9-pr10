using System.Windows;
using System.Windows.Controls;
using BeautySalon.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon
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

            using (var db = new BeautyContext())
            {
                var user = db.Users.Include(u => u.Role).FirstOrDefault(u => u.Login == LoginBox.Text && u.Password == hash);
                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль");
                    return;
                }
                if (user.IsFrozen)
                {
                    MessageBox.Show("Аккаунт заморожен");
                    return;
                }
                App.CurrentUser = user;
            }

            App.MainWin.UpdateMenu();
            App.MainWin.GoHome();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            App.MainWin.Open(() => new RegisterPage());
        }
    }
}
