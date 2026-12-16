using EquipmentRental.DataAccess.Entities;

namespace EquipmentRental.DataAccess.Interfaces;

public interface IRentalOrderDetailDAO
{
    Task<List<RentalOrderDetail>> GetByOrderIdAsync(int rentalOrderId);
    Task<List<RentalOrderDetail>> GetDetailsInDateRangeAsync(DateTime fromDate, DateTime toDate);
    Task AddRangeAsync(IEnumerable<RentalOrderDetail> details);
    void Update(RentalOrderDetail detail);
    Task<int> SaveChangesAsync();
}
