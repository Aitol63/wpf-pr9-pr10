using System.Windows.Controls;
using BuilderPC.Models;
using Microsoft.EntityFrameworkCore;

namespace BuilderPC
{
    public partial class AssembliesPage : Page
    {
        public AssembliesPage()
        {
            InitializeComponent();

            // Сборки вместе с их комплектующими (нужно для подсчёта цены)
            using (var db = new BuilderPcContext())
            {
                AssembliesGrid.ItemsSource = db.Assemblies
                    .Include(a => a.Partassemblies).ThenInclude(pa => pa.Part)
                    .ToList();
            }
        }

        // Выбрали сборку — показываем её комплектующие
        private void AssembliesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var assembly = AssembliesGrid.SelectedItem as Assembly;
            if (assembly == null) return;

            var ids = assembly.Partassemblies.Select(pa => pa.Partid).ToList();

            using (var db = new BuilderPcContext())
            {
                PartsGrid.ItemsSource = db.PartsWithDetails().Where(p => ids.Contains(p.Id)).ToList();
            }

            TitleText.Text = assembly.Name;
            TotalText.Text = "Цена сборки: " + assembly.TotalPriceText;
        }
    }
}
