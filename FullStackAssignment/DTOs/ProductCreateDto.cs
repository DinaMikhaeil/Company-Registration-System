namespace FullStackAssignment.DTOs
{
    public class ProductCreateDto
    {
        public string Category { get; set; } = null!;
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public int MinimumQuantity { get; set; }
        public double DiscountRate { get; set; }
        public IFormFile? Image { get; set; }
    }
}
