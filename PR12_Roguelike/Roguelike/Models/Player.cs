namespace Roguelike.Models
{
    public class Player : Character
    {
        public Weapon Weapon { get; private set; }
        public Armor Armor { get; private set; }

        public bool IsFrozen { get; set; }

        public Player() : base("Герой", 300)
        {
            Weapon = new Weapon("Кастет", "/Images/fist.png", 15);
            Armor = new Armor("Рубаха", "/Images/clothes.png", 2);
        }

        public override int Attack
        {
            get { return Weapon.Damage; }
        }

        public override int Defense
        {
            get { return Armor.Defense; }
        }

        public void Equip(Weapon weapon)
        {
            Weapon = weapon;
        }

        public void Equip(Armor armor)
        {
            Armor = armor;
        }
    }
}
