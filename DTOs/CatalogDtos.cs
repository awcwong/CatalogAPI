namespace CatalogAPI.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string Currency { get; set; } = "GBP";
        public bool IsActive { get; set; }
        public string? Category { get; set; }
    }

    public class InventoryDto
    {
        public string Sku { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }

    public class UpdateInventoryRequest
    {
        public int Quantity { get; set; }
    }
}