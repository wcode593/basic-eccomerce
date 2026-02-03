
namespace dv_apicommerce.Models.Dtos
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string description { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public string? ImgUrl { get; set; }
        public string? ImgUrlLocal { get; set; }
        public string SKU { get; set; } = string.Empty; // PROD-001-BLK-M

        public int Stock { get; set; }

        public DateTime CreationDate { get; set; } = DateTime.Now;
        public DateTime? UpdateDate { get; set; } = null;

        // * Foreign Key
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
