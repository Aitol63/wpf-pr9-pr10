namespace Roguelike.Models
{
    // Гоблин: HP 30, атака 12, защита 3, шанс крита 20%
    public class Goblin : Enemy
    {
        public Goblin() : base("Гоблин", 30, 12, 3, "/Images/goblin.png")
        {
        }

        public override int CritChance
        {
            get { return 20; }
        }

        public override string AbilityText
        {
            get { return "Крит 20% (урон ×2)"; }
        }
    }
}
