using System.Windows;
using System.Windows.Controls;
using BuilderPC.Models;

namespace BuilderPC
{
    public partial class SelectPartPage : Page
    {
        private List<Basepart> allParts;

        public SelectPartPage()
        {
            InitializeComponent();

            using (var db = new BuilderPcContext())
            {
                allParts = db.PartsWithDetails().OrderBy(p => p.Name).ToList();

                var types = db.Parttypes.ToList();
                types.Insert(0, new Parttype { Id = 0, Name = "Все типы" });
                TypeBox.ItemsSource = types;
                TypeBox.SelectedIndex = 0;

                var manufacturers = db.Manufacturers.Where(m => m.Baseparts.Any()).OrderBy(m => m.Name).ToList();
                manufacturers.Insert(0, new Manufacturer { Id = 0, Name = "Все производители" });
                ManufacturerBox.ItemsSource = manufacturers;
                ManufacturerBox.SelectedIndex = 0;
            }

            ShowParts();
        }

        private void ShowParts()
        {
            if (allParts == null) return;

            var parts = allParts;

            var type = TypeBox.SelectedItem as Parttype;
            if (type != null && type.Id != 0)
            {
                parts = parts.Where(p => p.Parttypeid == type.Id).ToList();
            }

            var manufacturer = ManufacturerBox.SelectedItem as Manufacturer;
            if (manufacturer != null && manufacturer.Id != 0)
            {
                parts = parts.Where(p => p.Manufacturerid == manufacturer.Id).ToList();
            }

            string text = SearchBox.Text.ToLower();
            if (text != "")
            {
                parts = parts.Where(p => p.Name.ToLower().Contains(text)).ToList();
            }

            PartsGrid.ItemsSource = parts;
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            ShowParts();
        }

        private void Choose_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            var part = allParts.First(p => p.Id == id);

            if (part.Parttype.Name != "StorageDevice")
            {
                App.Build.RemoveAll(p => p.Parttypeid == part.Parttypeid);
            }
            App.Build.Add(part);

            NavigationService.Navigate(new BuildPage());
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new BuildPage());
        }
    }
}
