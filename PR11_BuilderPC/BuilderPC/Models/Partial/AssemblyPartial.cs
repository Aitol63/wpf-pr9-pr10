namespace BuilderPC.Models
{
    public partial class Assembly
    {
        public int PartsCount
        {
            get { return Partassemblies.Count; }
        }

        public string TotalPriceText
        {
            get { return Partassemblies.Sum(pa => pa.Part.Price).ToString("0") + " руб."; }
        }
    }
}
