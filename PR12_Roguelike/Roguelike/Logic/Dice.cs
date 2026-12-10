namespace Roguelike.Logic
{
    // Генератор случайных чисел. Все шансы и случайные величины в игре берутся отсюда.
    public static class Dice
    {
        private static readonly Random random = new Random();

        // Сработал ли шанс percent% (например Chance(20) — 20%)
        public static bool Chance(int percent)
        {
            return random.Next(100) < percent;
        }

        // Случайное целое от min до max включительно
        public static int Next(int min, int max)
        {
            return random.Next(min, max + 1);
        }

        // Случайное дробное от min до max (например 0.7 … 1.0)
        public static double Range(double min, double max)
        {
            return min + random.NextDouble() * (max - min);
        }
    }
}
