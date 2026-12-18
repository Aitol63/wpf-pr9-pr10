namespace Roguelike.Models
{
    public class Weapon : Item
    {
        public int Damage { get; private set; }

        public Weapon(string name, string imagePath, int damage) : base(name, imagePath)
        {
            Damage = damage;
        }

        public override string Description
        {
            get { return Name + " (урон " + Damage + ")"; }
        }
    }
}
