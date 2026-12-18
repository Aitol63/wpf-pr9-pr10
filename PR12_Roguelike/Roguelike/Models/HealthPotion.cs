namespace Roguelike.Models
{
    public class HealthPotion : Item
    {
        public HealthPotion() : base("Зелье здоровья", "/Images/potion.png")
        {
        }

        public override string Description
        {
            get { return "Зелье здоровья (полностью лечит)"; }
        }
    }
}
