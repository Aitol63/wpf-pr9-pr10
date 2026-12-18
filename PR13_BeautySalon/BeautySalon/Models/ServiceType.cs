using System.ComponentModel.DataAnnotations.Schema;

namespace BeautySalon.Models
{
    public class ServiceType
    {
        public int Id { get; set; }
        public string Name { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public string PriceText
        {
            get { return Price.ToString("0") + " руб."; }
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
