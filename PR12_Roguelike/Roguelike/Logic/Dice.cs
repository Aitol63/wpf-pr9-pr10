namespace Roguelike.Logic
{
    public static class Dice
    {
        private static readonly Random random = new Random();

        public static bool Chance(int percent)
        {
            return random.Next(100) < percent;
        }

        public static int Next(int min, int max)
        {
            return random.Next(min, max + 1);
        }

        public static double Range(double min, double max)
        {
            return min + random.NextDouble() * (max - min);
        }
    }
}
