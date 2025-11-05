namespace FullStackAssignment.Models
{
    // Models/Product.cs
    public class Product
    {
        public int Id { get; set; }
        public string Category { get; set; } = null!;
        public string ProductCode { get; set; } = null!; // e.g. P01 unique
        public string Name { get; set; } = null!;
        public string? ImageFileName { get; set; }
        public decimal Price { get; set; }
        public int MinimumQuantity { get; set; }
        public double DiscountRate { get; set; } // 0..100
    }

    // Models/User.cs
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; } = null!; // unique
        public string Email { get; set; } = null!; // unique
        public byte[] PasswordHash { get; set; } = null!;
        public byte[] PasswordSalt { get; set; } = null!;
        public DateTime? LastLogin { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }
    }

}
