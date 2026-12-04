namespace Cinema
{
    // Сеанс
    public class Session
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public Movie Movie { get; set; }
        public int HallId { get; set; }
        public Hall Hall { get; set; }
        public DateTime Date { get; set; }
        public decimal Price { get; set; }
    }
}
