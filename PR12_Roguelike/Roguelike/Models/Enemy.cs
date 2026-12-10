namespace Roguelike.Models
{
    // Базовый класс врага. Конкретные враги (Goblin, Skeleton, Mage) наследуются от него
    public abstract class Enemy : Character
    {
        private readonly int attack;
        private readonly int defense;

        public string ImagePath { get; protected set; }

        protected Enemy(string name, int hp, int attack, int defense, string imagePath) : base(name, hp)
        {
            this.attack = attack;
            this.defense = defense;
            ImagePath = imagePath;
        }

        public override int Attack
        {
            get { return attack; }
        }

        public override int Defense
        {
            get { return defense; }
        }

        // Особые способности. По умолчанию их нет, наследники переопределяют (virtual / override)
        public virtual int CritChance          // шанс крита в процентах (урон ×2)
        {
            get { return 0; }
        }

        public virtual int FreezeChance        // шанс заморозки в процентах
        {
            get { return 0; }
        }

        public virtual bool IgnoresDefense     // игнорирует защиту игрока
        {
            get { return false; }
        }

        // Описание особенности для показа на экране
        public abstract string AbilityText { get; }

        // Текст для карточки врага
        public string HpText
        {
            get { return "HP " + Hp + " / " + MaxHp; }
        }

        public string StatsText
        {
            get { return "Атака " + Attack + ", защита " + Defense; }
        }
    }
}
