namespace Roguelike.Models
{
    public class Skeleton : Enemy
    {
        public Skeleton() : base("Скелет", 40, 10, 5, "/Images/skeleton.png")
        {
        }

        public override bool IgnoresDefense
        {
            get { return true; }
        }

        public override string AbilityText
        {
            get { return "Игнорирует защиту"; }
        }
    }
}
