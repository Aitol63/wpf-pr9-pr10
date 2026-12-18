namespace Roguelike.Models
{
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
