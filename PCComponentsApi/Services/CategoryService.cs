using Microsoft.EntityFrameworkCore;
using PCComponentsApi.Data;
using PCComponentsApi.Models;

namespace PCComponentsApi.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _context;

    public CategoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Category>> GetAllAsync()
    {
        return await _context.Categories
            .Include(c => c.Products)
            .ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Category> CreateAsync(CreateCategoryRequest request)
    {
        var category = new Category
        {
            Name = request.Name,
            Description = request.Description,
            CreatedAt = DateTime.UtcNow
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return category;
    }

    public async Task<Category?> UpdateAsync(int id, UpdateCategoryRequest request)
    {
        var category = await _context.Categories.FindAsync(id);
        
        if (category == null)
            return null;

        category.Name = request.Name;
        category.Description = request.Description;

        await _context.SaveChangesAsync();

        return category;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        
        if (category == null)
            return false;

        // Check if category has products
        if (category.Products.Any())
        {
            throw new Exception("Cannot delete category with existing products");
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        
        return true;
    }
}
