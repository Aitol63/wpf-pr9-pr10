namespace Roguelike.Models
{
    // Базовый класс для всех персонажей (игрок и враги).
    // abstract — объект этого класса создать нельзя, только наследников.
    public abstract class Character
    {
        public string Name { get; protected set; }
        public int MaxHp { get; protected set; }

        // Здоровье меняется только через методы ниже (инкапсуляция)
        public int Hp { get; private set; }

        // Атака и защита у игрока и врагов считаются по-разному,
        // поэтому они abstract — каждый наследник реализует их сам (полиморфизм)
        public abstract int Attack { get; }
        public abstract int Defense { get; }

        public bool IsAlive
        {
            get { return Hp > 0; }
        }

        protected Character(string name, int maxHp)
        {
            Name = name;
            MaxHp = maxHp;
            Hp = maxHp;
        }

        // Уменьшить здоровье (сколько — считает CombatService, не персонаж)
        public void LoseHp(int amount)
        {
            Hp = Math.Max(0, Hp - amount);
        }

        // Полностью вылечиться
        public void HealFull()
        {
            Hp = MaxHp;
        }
    }
}
