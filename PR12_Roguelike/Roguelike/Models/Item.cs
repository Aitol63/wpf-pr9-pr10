namespace Roguelike.Models
{
    // Базовый класс предмета из сундука
    public abstract class Item
    {
        public string Name { get; private set; }
        public string ImagePath { get; private set; }

        protected Item(string name, string imagePath)
        {
            Name = name;
            ImagePath = imagePath;
        }

        // Описание предмета — у каждого своё (полиморфизм)
        public abstract string Description { get; }
    }
}
