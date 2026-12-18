using System.Windows;
using System.Windows.Controls;
using BeautySalon.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon
{
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new BeautyContext())
            {
                UsersGrid.ItemsSource = db.Users.Include(u => u.Role).OrderBy(u => u.Id).ToList();
            }
        }

        private User Selected()
        {
            var selected = UsersGrid.SelectedItem as User;
            if (selected == null)
            {
                MessageBox.Show("Выберите пользователя в списке");
            }
            return selected;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var window = new UserWindow(0);
            window.ShowDialog();
            LoadData();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var selected = Selected();
            if (selected == null) return;

            var window = new UserWindow(selected.Id);
            window.ShowDialog();
            LoadData();
        }

        private void Freeze_Click(object sender, RoutedEventArgs e)
        {
            var selected = Selected();
            if (selected == null) return;

            if (selected.Id == App.CurrentUser.Id)
            {
                MessageBox.Show("Нельзя заморозить самого себя");
                return;
            }

            using (var db = new BeautyContext())
            {
                var user = db.Users.Find(selected.Id);
                user.IsFrozen = !user.IsFrozen;
                db.SaveChanges();
            }
            LoadData();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var selected = Selected();
            if (selected == null) return;

            if (selected.Id == App.CurrentUser.Id)
            {
                MessageBox.Show("Нельзя удалить самого себя");
                return;
            }

            using (var db = new BeautyContext())
            {
                bool used = db.Appointments.Any(a => a.MasterId == selected.Id || a.ClientId == selected.Id)
                            || db.Orders.Any(o => o.UserId == selected.Id);
                if (used)
                {
                    MessageBox.Show("У пользователя есть записи или заказы, его нельзя удалить. Заморозьте его.");
                    return;
                }

                var answer = MessageBox.Show("Удалить пользователя " + selected.FullName + "?", "Подтверждение", MessageBoxButton.YesNo);
                if (answer != MessageBoxResult.Yes) return;

                db.CartItems.RemoveRange(db.CartItems.Where(c => c.UserId == selected.Id));
                db.MasterServices.RemoveRange(db.MasterServices.Where(m => m.MasterId == selected.Id));
                db.Users.Remove(db.Users.Find(selected.Id));
                db.SaveChanges();
            }
            LoadData();
        }
    }
}
