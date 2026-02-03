using System;
using dv_apicommerce.Data;
using dv_apicommerce.Models.Dtos;
using dv_apicommerce.Repository.IRepository;
namespace dv_apicommerce.Repository;

public class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _db;

    public CategoryRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public bool CategoryExists(int id) => _db.Categories.Any(c => c.Id == id);

    public bool CategoryExists(string name) => _db.Categories.Any(c => c.Name.ToLower().Trim() == name.ToLower().Trim());


    public bool CreateCategory(Category category)
    {
        category.CreationDate = DateTime.Now;
        _db.Categories.Add(category);
        return Save();
    }

    public bool DeleteCategory(Category category)
    {
        _db.Categories.Remove(category);
        return Save();
    }

    public ICollection<Category> GetCategories() => _db.Categories.OrderBy(c => c.Name).ToList();

    public Category GetCategory(int id)
    {
        return _db.Categories.FirstOrDefault(c => c.Id == id);
    }

    public bool Save() => _db.SaveChanges() >= 0;


    public bool UpdateCategory(Category category)
    {
        category.CreationDate = DateTime.Now;
        _db.Categories.Update(category);
        return Save();
    }
}
