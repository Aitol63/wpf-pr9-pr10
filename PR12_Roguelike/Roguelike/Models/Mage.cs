namespace Roguelike.Models
{
    // Маг: HP 25, атака 15, защита 2, шанс заморозки 15%
    public class Mage : Enemy
    {
        public Mage() : base("Маг", 25, 15, 2, "/Images/mage.png")
        {
        }

        public override int FreezeChance
        {
            get { return 15; }
        }

        public override string AbilityText
        {
            get { return "Заморозка 15%"; }
        }
    }
}
