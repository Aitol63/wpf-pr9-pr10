using System.Windows;
using BeautySalon.Models;

namespace BeautySalon
{
    public partial class UserWindow : Window
    {
        private int userId;

        public UserWindow(int userId)
        {
            InitializeComponent();
            this.userId = userId;

            using (var db = new BeautyContext())
            {
                var roles = db.Roles.OrderBy(r => r.Id).ToList();
                RoleBox.ItemsSource = roles;
                RoleBox.DisplayMemberPath = "Name";

                if (userId == 0)
                {
                    Title = "Новый пользователь";
                    RoleBox.SelectedIndex = 0;
                }
                else
                {
                    var user = db.Users.Find(userId);
                    LoginBox.Text = user.Login;
                    FullNameBox.Text = user.FullName;
                    PhoneBox.Text = user.Phone;
                    RoleBox.SelectedIndex = roles.FindIndex(r => r.Id == user.RoleId);
                    PasswordLabel.Text = "Новый пароль (оставьте пустым, чтобы не менять):";
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (LoginBox.Text.Trim() == "" || FullNameBox.Text.Trim() == "" || PhoneBox.Text.Trim() == "")
            {
                MessageBox.Show("Заполните логин, ФИО и телефон");
                return;
            }
            if (userId == 0 && PasswordBox.Text.Length < 4)
            {
                MessageBox.Show("Пароль не короче 4 символов");
                return;
            }
            if (userId != 0 && PasswordBox.Text != "" && PasswordBox.Text.Length < 4)
            {
                MessageBox.Show("Пароль не короче 4 символов");
                return;
            }

            using (var db = new BeautyContext())
            {
                string login = LoginBox.Text.Trim();
                if (db.Users.Any(u => u.Login == login && u.Id != userId))
                {
                    MessageBox.Show("Такой логин уже занят");
                    return;
                }

                User user;
                if (userId == 0)
                {
                    user = new User();
                    db.Users.Add(user);
                }
                else
                {
                    user = db.Users.Find(userId);
                }

                user.Login = login;
                user.FullName = FullNameBox.Text.Trim();
                user.Phone = PhoneBox.Text.Trim();
                user.RoleId = ((Role)RoleBox.SelectedItem).Id;
                if (PasswordBox.Text != "")
                {
                    user.Password = User.Hash(PasswordBox.Text);
                }
                db.SaveChanges();
            }

            DialogResult = true;
        }
    }
}
