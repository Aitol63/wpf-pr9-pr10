namespace Cinema
{
    // Фильм
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public double Rating { get; set; }
        public DateTime StartDate { get; set; }   // дата начала показа
        public string AgeLimit { get; set; }      // возрастной рейтинг, например 12+
        public string Genres { get; set; }
        public string ImagePath { get; set; }
    }
}
