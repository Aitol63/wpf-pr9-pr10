using System.Windows;
using System.Windows.Controls;
using BuilderPC.Models;

namespace BuilderPC
{
    public partial class SelectPartPage : Page
    {
        // Все комплектующие из базы (загружаются один раз)
        private List<Basepart> allParts;

        public SelectPartPage()
        {
            InitializeComponent();

            using (var db = new BuilderPcContext())
            {
                allParts = db.PartsWithDetails().OrderBy(p => p.Name).ToList();

                // Список типов + пункт «Все»
                var types = db.Parttypes.ToList();
                types.Insert(0, new Parttype { Id = 0, Name = "Все типы" });
                TypeBox.ItemsSource = types;
                TypeBox.SelectedIndex = 0;

                // Производители, у которых есть комплектующие + пункт «Все»
                var manufacturers = db.Manufacturers.Where(m => m.Baseparts.Any()).OrderBy(m => m.Name).ToList();
                manufacturers.Insert(0, new Manufacturer { Id = 0, Name = "Все производители" });
                ManufacturerBox.ItemsSource = manufacturers;
                ManufacturerBox.SelectedIndex = 0;
            }

            ShowParts();
        }

        // Поиск и фильтрация
        private void ShowParts()
        {
            if (allParts == null) return;   // страница ещё загружается

            var parts = allParts;

            // Фильтр по типу
            var type = TypeBox.SelectedItem as Parttype;
            if (type != null && type.Id != 0)
            {
                parts = parts.Where(p => p.Parttypeid == type.Id).ToList();
            }

            // Фильтр по производителю
            var manufacturer = ManufacturerBox.SelectedItem as Manufacturer;
            if (manufacturer != null && manufacturer.Id != 0)
            {
                parts = parts.Where(p => p.Manufacturerid == manufacturer.Id).ToList();
            }

            // Поиск по названию
            string text = SearchBox.Text.ToLower();
            if (text != "")
            {
                parts = parts.Where(p => p.Name.ToLower().Contains(text)).ToList();
            }

            PartsGrid.ItemsSource = parts;
        }

        // Вызывается при вводе текста поиска и при выборе в списках
        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            ShowParts();
        }

        private void Choose_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            var part = allParts.First(p => p.Id == id);

            // Каждого типа — одно комплектующее (старое заменяем), а накопителей можно несколько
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
