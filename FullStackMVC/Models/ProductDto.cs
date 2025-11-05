namespace FullStackMVC.Models
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string? ProductCode { get; set; }
        public string? Name { get; set; }
        public string? Category { get; set; }
        public double Price { get; set; }
        public int MinimumQuantity { get; set; }
        public double DiscountRate { get; set; }
        public string? ImageFileName { get; set; }
    }
}
