namespace Roguelike.Models
{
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

        public virtual int CritChance
        {
            get { return 0; }
        }

        public virtual int FreezeChance
        {
            get { return 0; }
        }

        public virtual bool IgnoresDefense
        {
            get { return false; }
        }

        public abstract string AbilityText { get; }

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
