using EquipmentRental.DataAccess.Data;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.DataAccess.DAOs;

public class CategoryDAO : ICategoryDAO
{
    private readonly RentalDbContext _context;

    public CategoryDAO(RentalDbContext context)
    {
        _context = context;
    }

    public Task<List<Category>> GetAllAsync()
    {
        return _context.Categories
            .AsNoTracking()
            .Include(c => c.Equipments)
            .OrderBy(c => c.CategoryName)
            .ToListAsync();
    }

    public Task<Category?> GetByIdAsync(int categoryId)
    {
        return _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == categoryId);
    }

    public Task<bool> ExistsByNameAsync(string categoryName, int? excludeCategoryId = null)
    {
        string normalized = categoryName.Trim().ToLower();
        return _context.Categories.AnyAsync(c =>
            c.CategoryName.ToLower() == normalized &&
            (!excludeCategoryId.HasValue || c.CategoryId != excludeCategoryId.Value));
    }

    public Task<bool> HasEquipmentsAsync(int categoryId)
    {
        return _context.Equipments.AnyAsync(e => e.CategoryId == categoryId);
    }

    public async Task AddAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
    }

    public void Update(Category category)
    {
        _context.Categories.Update(category);
    }

    public void Delete(Category category)
    {
        _context.Categories.Remove(category);
    }

    public Task<int> SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}
