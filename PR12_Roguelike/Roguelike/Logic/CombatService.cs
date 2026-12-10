using Roguelike.Models;

namespace Roguelike.Logic
{
    // Расчёт боя: кто сколько урона получает.
    // Персонажи сами урон не считают — это ответственность только этого класса.
    public static class CombatService
    {
        // Игрок бьёт врага. Возвращает текст для журнала
        public static string PlayerAttack(Player player, Enemy enemy)
        {
            int damage = Math.Max(1, player.Attack - enemy.Defense);
            enemy.LoseHp(damage);

            string text = "Вы бьёте: " + enemy.Name + " -" + damage + " HP";
            if (!enemy.IsAlive)
            {
                text += ". " + enemy.Name + " повержен!";
            }
            return text;
        }

        // Враг бьёт игрока. playerDefends — игрок выбрал «Защиту» в этот ход
        public static string EnemyAttack(Enemy enemy, Player player, bool playerDefends)
        {
            // Защита: 40% шанс полностью уклониться
            if (playerDefends && Dice.Chance(40))
            {
                return enemy.Name + " атакует, но вы уклонились!";
            }

            int damage = enemy.Attack;
            string text = enemy.Name + " атакует";

            // Критический удар — урон ×2
            if (Dice.Chance(enemy.CritChance))
            {
                damage = damage * 2;
                text += " (КРИТ ×2)";
            }

            // Не уклонились — срабатывает блок: минус 70–100% от защиты игрока
            if (playerDefends)
            {
                if (enemy.IgnoresDefense)
                {
                    text += ", ваша защита не помогла";
                }
                else
                {
                    int block = (int)Math.Round(player.Defense * Dice.Range(0.7, 1.0));
                    damage = damage - block;
                    text += ", блок " + block;
                }
            }

            damage = Math.Max(0, damage);
            player.LoseHp(damage);
            text += ": -" + damage + " HP";

            // Заморозка — игрок пропустит следующий ход
            if (Dice.Chance(enemy.FreezeChance))
            {
                player.IsFrozen = true;
                text += ". Вы заморожены!";
            }
            return text;
        }
    }
}
