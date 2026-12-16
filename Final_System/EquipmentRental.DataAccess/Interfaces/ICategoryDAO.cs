using EquipmentRental.DataAccess.Entities;

namespace EquipmentRental.DataAccess.Interfaces;

public interface ICategoryDAO
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int categoryId);
    Task<bool> ExistsByNameAsync(string categoryName, int? excludeCategoryId = null);
    Task<bool> HasEquipmentsAsync(int categoryId);
    Task AddAsync(Category category);
    void Update(Category category);
    void Delete(Category category);
    Task<int> SaveChangesAsync();
}
