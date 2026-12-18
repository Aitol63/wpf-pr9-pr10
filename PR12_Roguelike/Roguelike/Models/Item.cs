namespace Roguelike.Models
{
    public abstract class Item
    {
        public string Name { get; private set; }
        public string ImagePath { get; private set; }

        protected Item(string name, string imagePath)
        {
            Name = name;
            ImagePath = imagePath;
        }

        public abstract string Description { get; }
    }
}
