
namespace dv_apicommerce.Models.Dtos
{
    public class CreateProductDto
    {
        public string Name { get; set; } = string.Empty;

        public string description { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public string? ImgUrl { get; set; }
        public IFormFile? Image { get; set; }

        public string SKU { get; set; } = string.Empty;

        public int Stock { get; set; }

        public DateTime? UpdateDate { get; set; } = null;

        // * Foreign Key
        public int CategoryId { get; set; }
    }
}
