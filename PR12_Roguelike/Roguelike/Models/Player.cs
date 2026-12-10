namespace Roguelike.Models
{
    // Игрок: здоровье + одно оружие и одни доспехи
    public class Player : Character
    {
        public Weapon Weapon { get; private set; }
        public Armor Armor { get; private set; }

        // Заморожен — пропускает следующий ход
        public bool IsFrozen { get; set; }

        public Player() : base("Герой", 300)
        {
            Weapon = new Weapon("Старый нож", "/Images/fist.png", 15);
            Armor = new Armor("Рубаха", "/Images/clothes.png", 2);
        }

        // Атака игрока = урон оружия
        public override int Attack
        {
            get { return Weapon.Damage; }
        }

        // Защита игрока = защита доспехов
        public override int Defense
        {
            get { return Armor.Defense; }
        }

        public void Equip(Weapon weapon)
        {
            Weapon = weapon;
        }

        public void Equip(Armor armor)   // перегрузка метода: тот же метод для доспехов
        {
            Armor = armor;
        }
    }
}
