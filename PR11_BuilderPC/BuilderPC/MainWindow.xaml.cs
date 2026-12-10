using System.Windows;
using BuilderPC.Models;

namespace BuilderPC
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Проверяем, что база BuilderPC есть
            try
            {
                using (var db = new BuilderPcContext())
                {
                    db.Baseparts.Any();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось подключиться к базе BuilderPC.\n" +
                                "Выполните скрипт Database\\BuilderPC.sql в SSMS.\n\n" + ex.Message);
            }

            MainFrame.Navigate(new BuildPage());
        }

        private void Build_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new BuildPage());
        }

        private void Assemblies_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new AssembliesPage());
        }
    }
}
