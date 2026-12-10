using System.Windows;
using System.Windows.Controls;
using BuilderPC.Models;

namespace BuilderPC
{
    public partial class BuildPage : Page
    {
        public BuildPage()
        {
            InitializeComponent();
            ShowBuild();
        }

        // Показать сборку, её цену и результат проверки совместимости
        private void ShowBuild()
        {
            PartsGrid.ItemsSource = null;
            PartsGrid.ItemsSource = App.Build;

            TotalText.Text = App.Build.Sum(p => p.Price).ToString("0") + " руб.";

            var messages = Compatibility.Check(App.Build);
            messages.AddRange(Compatibility.Missing(App.Build));
            if (messages.Count == 0)
            {
                messages.Add("Все комплектующие совместимы");
            }
            ProblemsList.ItemsSource = messages;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new SelectPartPage());
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            var selected = PartsGrid.SelectedItem as Basepart;
            if (selected == null)
            {
                MessageBox.Show("Выберите комплектующее в списке");
                return;
            }
            App.Build.Remove(selected);
            ShowBuild();
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            App.Build.Clear();
            ShowBuild();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Проверки перед сохранением
            if (NameBox.Text == "" || AuthorBox.Text == "")
            {
                MessageBox.Show("Введите название сборки и имя автора");
                return;
            }

            var problems = Compatibility.Check(App.Build);
            problems.AddRange(Compatibility.Missing(App.Build));
            if (problems.Count > 0)
            {
                MessageBox.Show("Сборку нельзя сохранить:\n" + string.Join("\n", problems));
                return;
            }

            // Сохраняем сборку и её комплектующие в базу
            using (var db = new BuilderPcContext())
            {
                var assembly = new Assembly();
                assembly.Name = NameBox.Text;
                assembly.Author = AuthorBox.Text;

                foreach (var part in App.Build)
                {
                    assembly.Partassemblies.Add(new Partassembly { Partid = part.Id });
                }

                db.Assemblies.Add(assembly);
                db.SaveChanges();
            }

            MessageBox.Show("Сборка «" + NameBox.Text + "» сохранена!");
            App.Build.Clear();
            NameBox.Text = "";
            AuthorBox.Text = "";
            ShowBuild();
        }
    }
}
