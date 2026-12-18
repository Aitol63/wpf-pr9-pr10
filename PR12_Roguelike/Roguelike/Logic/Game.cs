using Roguelike.Models;

namespace Roguelike.Logic
{
    public class Game
    {
        public Player Player { get; private set; }
        public int Floor { get; private set; }
        public List<Enemy> Enemies { get; private set; }
        public Item FoundItem { get; private set; }
        public GameLog Log { get; private set; }

        public Game()
        {
            Player = new Player();
            Enemies = new List<Enemy>();
            Log = new GameLog();
            Log.Add("Вы спускаетесь в подземелье...");
            NextFloor();
        }

        public bool InBattle
        {
            get { return Enemies.Any(e => e.IsAlive); }
        }

        public bool IsOver
        {
            get { return !Player.IsAlive; }
        }

        public bool CanGoNext
        {
            get { return !InBattle && FoundItem == null && !IsOver; }
        }

        public void NextFloor()
        {
            Floor++;
            Enemies = new List<Enemy>();
            FoundItem = null;
            Player.IsFrozen = false;
            Log.Add("--- Этаж " + Floor + " ---");

            if (Floor % 10 == 0)
            {
                var boss = EnemyFactory.CreateRandomBoss();
                Enemies.Add(boss);
                Log.Add("Перед вами БОСС: " + boss.Name + "!");
            }
            else if (Dice.Chance(50))
            {
                Enemies = EnemyFactory.CreateGroup();
                Log.Add("На вас напали: " + string.Join(", ", Enemies.Select(e => e.Name)));
            }
            else
            {
                OpenChest();
            }
        }

        private void OpenChest()
        {
            var item = ItemFactory.CreateRandomItem();
            Log.Add("Вы нашли сундук: " + item.Description);

            if (item is HealthPotion)
            {
                Player.HealFull();
                Log.Add("Вы выпили зелье — здоровье полностью восстановлено");
            }
            else
            {
                FoundItem = item;
            }
        }

        public void Attack(Enemy target)
        {
            PlayerTurn(target, false);
        }

        public void Defend()
        {
            PlayerTurn(null, true);
        }

        private void PlayerTurn(Enemy target, bool defend)
        {
            if (!InBattle || IsOver) return;

            if (Player.IsFrozen)
            {
                Log.Add("Вы заморожены и пропускаете ход");
                Player.IsFrozen = false;
                defend = false;
            }
            else if (defend)
            {
                Log.Add("Вы встаёте в защиту");
            }
            else
            {
                if (target == null || !target.IsAlive)
                {
                    target = Enemies.First(e => e.IsAlive);
                }
                Log.Add(CombatService.PlayerAttack(Player, target));
            }

            foreach (var enemy in Enemies.Where(e => e.IsAlive))
            {
                Log.Add(CombatService.EnemyAttack(enemy, Player, defend));
                if (IsOver)
                {
                    Log.Add("Вы погибли на этаже " + Floor);
                    return;
                }
            }

            if (!InBattle)
            {
                Log.Add("Все враги повержены! Можно идти дальше");
            }
        }

        public void TakeItem()
        {
            if (FoundItem is Weapon)
            {
                Player.Equip((Weapon)FoundItem);
            }
            else if (FoundItem is Armor)
            {
                Player.Equip((Armor)FoundItem);
            }
            Log.Add("Вы взяли: " + FoundItem.Description);
            FoundItem = null;
        }

        public void DropItem()
        {
            Log.Add("Вы выбросили: " + FoundItem.Description);
            FoundItem = null;
        }
    }
}
