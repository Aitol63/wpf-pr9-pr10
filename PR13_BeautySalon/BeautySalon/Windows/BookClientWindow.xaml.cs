using System.Windows;
using System.Windows.Controls;
using BeautySalon.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon
{
    public partial class BookClientWindow : Window
    {
        private int slotId;
        private List<User> clients;

        public BookClientWindow(int slotId)
        {
            InitializeComponent();
            this.slotId = slotId;

            using (var db = new BeautyContext())
            {
                var slot = db.Appointments.Include(a => a.Master).First(a => a.Id == slotId);
                InfoText.Text = "Мастер " + slot.Master.FullName + ", " + slot.FullDateText;

                clients = db.Users.Where(u => u.Role.Name == "Клиент" && !u.IsFrozen).OrderBy(u => u.FullName).ToList();
                ClientsList.ItemsSource = clients;

                ServiceBox.ItemsSource = db.MasterServices
                    .Where(m => m.MasterId == slot.MasterId)
                    .Select(m => m.ServiceType)
                    .OrderBy(s => s.Name)
                    .ToList();
                ServiceBox.SelectedIndex = 0;
            }

            PaymentBox.ItemsSource = new string[] { "Наличными", "Картой", "Переводом" };
            PaymentBox.SelectedIndex = 0;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string text = SearchBox.Text.ToLower();
            ClientsList.ItemsSource = clients.Where(c => c.FullName.ToLower().Contains(text) || c.Phone.Contains(text)).ToList();
        }

        private void Book_Click(object sender, RoutedEventArgs e)
        {
            var client = ClientsList.SelectedItem as User;
            var service = ServiceBox.SelectedItem as ServiceType;

            if (client == null)
            {
                MessageBox.Show("Выберите клиента");
                return;
            }
            if (service == null)
            {
                MessageBox.Show("У мастера нет услуг");
                return;
            }

            using (var db = new BeautyContext())
            {
                var slot = db.Appointments.Find(slotId);
                if (slot.Status != "Свободна")
                {
                    MessageBox.Show("Это время уже занято");
                    return;
                }

                slot.ClientId = client.Id;
                slot.ServiceTypeId = service.Id;
                slot.PaymentMethod = PaymentBox.SelectedItem.ToString();
                slot.Status = "Записан";
                db.SaveChanges();
            }

            MessageBox.Show("Клиент записан");
            DialogResult = true;
        }
    }
}
