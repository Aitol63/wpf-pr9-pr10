namespace Roguelike.Models
{
    public abstract class Character
    {
        public string Name { get; protected set; }
        public int MaxHp { get; protected set; }

        public int Hp { get; private set; }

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

        public void LoseHp(int amount)
        {
            Hp = Math.Max(0, Hp - amount);
        }

        public void HealFull()
        {
            Hp = MaxHp;
        }
    }
}
