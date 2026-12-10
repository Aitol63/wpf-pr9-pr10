namespace Roguelike.Models
{
    // Скелет: HP 40, атака 10, защита 5, игнорирует защиту игрока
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
