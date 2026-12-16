using EquipmentRental.DataAccess.Entities;

namespace EquipmentRental.DataAccess.Interfaces;

public interface IPaymentDAO
{
    Task<List<Payment>> GetByOrderIdAsync(int rentalOrderId);
    Task<List<Payment>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate);
    Task AddAsync(Payment payment);
    Task<int> SaveChangesAsync();
}
