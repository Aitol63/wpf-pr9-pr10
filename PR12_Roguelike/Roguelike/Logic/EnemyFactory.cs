using Roguelike.Models;

namespace Roguelike.Logic
{
    public static class EnemyFactory
    {
        public static Enemy CreateRandomEnemy()
        {
            int number = Dice.Next(1, 3);
            if (number == 1) return new Goblin();
            if (number == 2) return new Skeleton();
            return new Mage();
        }

        public static List<Enemy> CreateGroup()
        {
            var enemies = new List<Enemy>();
            int count = Dice.Next(1, 3);
            for (int i = 0; i < count; i++)
            {
                enemies.Add(CreateRandomEnemy());
            }
            return enemies;
        }

        public static Boss CreateRandomBoss()
        {
            int number = Dice.Next(1, 4);
            if (number == 1) return new Boss("ВВГ", new Goblin(), 2.0, 1.5, 1.2, 10, 0, "/Images/boss_vvg.png");
            if (number == 2) return new Boss("Ковальский", new Skeleton(), 2.5, 1.3, 1.4, 0, 0, "/Images/boss_kowalski.png");
            if (number == 3) return new Boss("Архимаг C++", new Mage(), 1.8, 1.6, 1.1, 0, 10, "/Images/boss_archmage.png");
            return new Boss("Пестов С––", new Skeleton(), 1.3, 1.8, 0.6, 0, 15, "/Images/boss_pestov.png");
        }
    }
}
