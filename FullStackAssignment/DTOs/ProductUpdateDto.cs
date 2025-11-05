namespace FullStackAssignment.DTOs
{
    public class ProductUpdateDto
    {
        public string? Category { get; set; }
        public string? Name { get; set; }
        public double? Price { get; set; }
        public int? MinimumQuantity { get; set; }
        public double? DiscountRate { get; set; }
        // Image update: نحافظ على نفس سلوك Create (multipart/form-data)
        public IFormFile? Image { get; set; }
    }
}
