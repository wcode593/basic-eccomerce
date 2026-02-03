using ApiCommerce.Repository.IRepository;
using dv_apicommerce.Data;
using dv_apicommerce.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace ApiEcommerce.Repository;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _db;
    public ProductRepository(ApplicationDbContext db) => _db = db;
    public bool BuyProduct(string name, int quantity)
    {
        if (string.IsNullOrWhiteSpace(name) || quantity <= 0) return false;
        var product = _db.Products.FirstOrDefault(p => p.Name.ToLower().Trim() == name.ToLower().Trim());
        if (product == null || product.Stock < quantity) return false;
        product.Stock -= quantity;
        _db.Products.Update(product);
        return Save();
    }

    public bool CreateProduct(Product product)
    {
        if (product == null) return false;
        product.CreationDate = DateTime.Now;
        product.UpdateDate = DateTime.Now;
        _db.Products.Add(product);
        return Save();
    }

    public bool DeleteProduct(Product product)
    {
        if (product == null) return false;
        _db.Products.Remove(product);
        return Save();
    }

    public Product? GetProduct(int id) => id > 0 ? _db.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == id) : null;

    public ICollection<Product> GetProducts() => _db.Products.Include(p => p.Category).OrderBy(p => p.Name).ToList();

    public ICollection<Product> GetProductsForCategory(int categoryId) =>
        categoryId > 0 ? _db.Products.Include(p => p.Category).Where(p => p.CategoryId == categoryId).OrderBy(p => p.Name).ToList()
                       : new List<Product>();

    public ICollection<Product> GetProductsInPage(int pageNumber, int pageSize) =>
        _db.Products.OrderBy(p => p.Id).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

    public int GetTotalProducts() => _db.Products.Count();

    public bool ProductExists(int id) => id > 0 && _db.Products.Any(p => p.Id == id);

    public bool ProductExists(string name) =>
        !string.IsNullOrWhiteSpace(name) && _db.Products.Any(p => p.Name.ToLower().Trim() == name.ToLower().Trim());

    public bool Save() => _db.SaveChanges() >= 0;

    public ICollection<Product> SearchProducts(string searchTerm)
    {
        IQueryable<Product> query = _db.Products;
        var searchTermLowered = searchTerm.ToLower().Trim();
        if (!string.IsNullOrEmpty(searchTerm))
        {
            query = query.Include(p => p.Category).Where(
              p => p.Name.ToLower().Trim().Contains(searchTermLowered) ||
              p.description.ToLower().Trim().Contains(searchTermLowered));
        }
        return query.OrderBy(p => p.Name).ToList();
    }

    public bool UpdateProduct(Product product)
    {
        if (product == null) return false;
        product.UpdateDate = DateTime.Now;
        _db.Products.Update(product);
        return Save();
    }
}
