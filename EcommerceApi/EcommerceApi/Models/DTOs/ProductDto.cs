namespace EcommerceApi.Models.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Category { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
        public decimal Price { get; set; }
        public int MinimumQuantity { get; set; }
        public decimal DiscountRate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreateProductDto
    {
        public string Category { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int MinimumQuantity { get; set; }
        public decimal DiscountRate { get; set; } = 0;
    }

    public class UpdateProductDto
    {
        public string? Category { get; set; }
        public string? ProductCode { get; set; }
        public string? Name { get; set; }
        public decimal? Price { get; set; }
        public int? MinimumQuantity { get; set; }
        public decimal? DiscountRate { get; set; }
    }
}
