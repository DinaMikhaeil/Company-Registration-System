namespace FullStackMVC.Models
{
    public class ProductCreateViewModel
    {
        public string? Category { get; set; }
        public string? Name { get; set; }
        public double Price { get; set; }
        public int MinimumQuantity { get; set; }
        public double DiscountRate { get; set; }
        public IFormFile? Image { get; set; }
    }
}
