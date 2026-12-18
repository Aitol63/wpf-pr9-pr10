using System.Windows;
using System.Windows.Controls;
using BeautySalon.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon
{
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (FullNameBox.Text == "" || PhoneBox.Text == "" || LoginBox.Text == "" || PasswordBox.Password == "")
            {
                MessageBox.Show("Заполните все поля");
                return;
            }
            if (!PhoneBox.Text.All(char.IsDigit) || PhoneBox.Text.Length < 10)
            {
                MessageBox.Show("Телефон: только цифры, не меньше 10");
                return;
            }
            if (PasswordBox.Password.Length < 4)
            {
                MessageBox.Show("Пароль не короче 4 символов");
                return;
            }

            using (var db = new BeautyContext())
            {
                if (db.Users.Any(u => u.Login == LoginBox.Text))
                {
                    MessageBox.Show("Такой логин уже занят");
                    return;
                }

                var user = new User();
                user.Login = LoginBox.Text;
                user.Password = User.Hash(PasswordBox.Password);
                user.FullName = FullNameBox.Text;
                user.Phone = PhoneBox.Text;
                user.RoleId = db.Roles.First(r => r.Name == "Клиент").Id;
                db.Users.Add(user);
                db.SaveChanges();

                App.CurrentUser = db.Users.Include(u => u.Role).First(u => u.Id == user.Id);
            }

            MessageBox.Show("Регистрация прошла успешно!");
            App.MainWin.UpdateMenu();
            App.MainWin.GoHome();
        }
    }
}
