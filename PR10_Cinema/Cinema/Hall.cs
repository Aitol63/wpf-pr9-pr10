namespace Cinema
{
    // Зал
    public class Hall
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Rating { get; set; }
        public int Rows { get; set; }    // количество рядов
        public int Seats { get; set; }   // мест в ряду
    }
}
