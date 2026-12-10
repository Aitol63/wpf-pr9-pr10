namespace Roguelike.Models
{
    // Доспехи
    public class Armor : Item
    {
        public int Defense { get; private set; }

        public Armor(string name, string imagePath, int defense) : base(name, imagePath)
        {
            Defense = defense;
        }

        public override string Description
        {
            get { return Name + " (защита " + Defense + ")"; }
        }
    }
}
