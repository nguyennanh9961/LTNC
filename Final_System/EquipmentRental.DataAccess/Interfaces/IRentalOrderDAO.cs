using EquipmentRental.DataAccess.Entities;

namespace EquipmentRental.DataAccess.Interfaces;

public interface IRentalOrderDAO
{
    Task<List<RentalOrder>> GetAllWithDetailsAsync();
    Task<List<RentalOrder>> GetActiveOrdersAsync(string? keyword = null, string? status = null);
    Task<RentalOrder?> GetByIdWithDetailsAsync(int rentalOrderId);
    Task<List<RentalOrder>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate);
    Task<List<RentalOrder>> GetOverdueOrdersAsync(DateTime asOfDate);
    Task<bool> ExistsByOrderCodeAsync(string orderCode);
    Task<int> CountByDatePrefixAsync(string datePrefix);
    Task AddAsync(RentalOrder order);
    void Update(RentalOrder order);
    Task<int> SaveChangesAsync();
}
