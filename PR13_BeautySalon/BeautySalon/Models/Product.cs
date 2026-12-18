using System.ComponentModel.DataAnnotations.Schema;

namespace BeautySalon.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public int Discount { get; set; }
        public double Rating { get; set; }
        public int ProductTypeId { get; set; }
        public ProductType ProductType { get; set; }
        public int ManufacturerId { get; set; }
        public Manufacturer Manufacturer { get; set; }
        public string ImagePath { get; set; }
        public bool IsFrozen { get; set; }

        public decimal FinalPrice
        {
            get { return Math.Round(Price * (100 - Discount) / 100, 0); }
        }

        public string FinalPriceText
        {
            get { return FinalPrice.ToString("0") + " руб."; }
        }

        public string DiscountText
        {
            get { return Discount > 0 ? "Скидка " + Discount + "% (было " + Price.ToString("0") + " руб.)" : ""; }
        }

        public bool HasBigDiscount
        {
            get { return Discount > 15; }
        }

        public string StatusText
        {
            get { return IsFrozen ? "Заморожен" : "Продаётся"; }
        }

        public string TypeName
        {
            get { return ProductType == null ? "" : ProductType.Name; }
        }

        public string ManufacturerName
        {
            get { return Manufacturer == null ? "" : Manufacturer.Name; }
        }
    }
}
