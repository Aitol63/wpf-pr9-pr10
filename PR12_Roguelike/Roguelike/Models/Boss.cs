namespace Roguelike.Models
{
    public class Boss : Enemy
    {
        private readonly Enemy race;
        private readonly int extraCrit;
        private readonly int extraFreeze;

        public Boss(string name, Enemy race, double hpMul, double attackMul, double defenseMul,
                    int extraCrit, int extraFreeze, string imagePath)
            : base(name,
                   (int)Math.Round(race.MaxHp * hpMul),
                   (int)Math.Round(race.Attack * attackMul),
                   (int)Math.Round(race.Defense * defenseMul),
                   imagePath)
        {
            this.race = race;
            this.extraCrit = extraCrit;
            this.extraFreeze = extraFreeze;
        }

        public override int CritChance
        {
            get { return race.CritChance + extraCrit; }
        }

        public override int FreezeChance
        {
            get { return race.FreezeChance + extraFreeze; }
        }

        public override bool IgnoresDefense
        {
            get { return race.IgnoresDefense; }
        }

        public override string AbilityText
        {
            get
            {
                var parts = new List<string> { "БОСС (" + race.Name + ")" };
                if (CritChance > 0) parts.Add("крит " + CritChance + "%");
                if (FreezeChance > 0) parts.Add("заморозка " + FreezeChance + "%");
                if (IgnoresDefense) parts.Add("игнорирует защиту");
                return string.Join(", ", parts);
            }
        }
    }
}
