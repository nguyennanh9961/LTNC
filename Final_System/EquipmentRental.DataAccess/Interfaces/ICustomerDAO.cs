using EquipmentRental.DataAccess.Entities;

namespace EquipmentRental.DataAccess.Interfaces;

public interface ICustomerDAO
{
    Task<List<Customer>> GetAllAsync(string? keyword = null);
    Task<Customer?> GetByIdAsync(int customerId);
    Task<bool> ExistsByPhoneAsync(string phone, int? excludeCustomerId = null);
    Task<bool> ExistsByIdentityCardAsync(string identityCard, int? excludeCustomerId = null);
    Task<bool> HasRentalOrdersAsync(int customerId);
    Task<List<RentalOrder>> GetRentalHistoryAsync(int customerId);
    Task AddAsync(Customer customer);
    void Update(Customer customer);
    void Delete(Customer customer);
    Task<int> SaveChangesAsync();
}
