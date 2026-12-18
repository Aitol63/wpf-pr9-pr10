namespace Roguelike.Models
{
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
