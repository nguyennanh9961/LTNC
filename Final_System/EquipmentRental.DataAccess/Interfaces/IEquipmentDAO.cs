using EquipmentRental.DataAccess.Entities;

namespace EquipmentRental.DataAccess.Interfaces;

public interface IEquipmentDAO
{
    Task<List<Equipment>> GetAllWithCategoryAsync();
    Task<List<Equipment>> GetAvailableAsync(
        string? keyword = null,
        int? categoryId = null,
        decimal? minRate = null,
        decimal? maxRate = null,
        bool onlyAvailable = true);
    Task<Equipment?> GetByIdAsync(int equipmentId);
    Task<List<Equipment>> GetByIdsAsync(IEnumerable<int> equipmentIds);
    Task<bool> ExistsByCodeAsync(string code, int? excludeEquipmentId = null);
    Task<bool> IsUsedInActiveRentalAsync(int equipmentId);
    Task<bool> HasRentalHistoryAsync(int equipmentId);
    Task AddAsync(Equipment equipment);
    void Update(Equipment equipment);
    void Delete(Equipment equipment);
    Task<int> SaveChangesAsync();
}
