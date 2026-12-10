namespace BuilderPC.Models
{
    // Дополнение к классу Assembly (сохранённая сборка)
    public partial class Assembly
    {
        // Сколько комплектующих в сборке
        public int PartsCount
        {
            get { return Partassemblies.Count; }
        }

        // Цена всей сборки = сумма цен комплектующих
        public string TotalPriceText
        {
            get { return Partassemblies.Sum(pa => pa.Part.Price).ToString("0") + " руб."; }
        }
    }
}
