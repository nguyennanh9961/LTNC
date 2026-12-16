using EquipmentRental.Business.DTOs;

namespace EquipmentRental.Business.Interfaces;

public interface ICustomerService
{
    Task<List<CustomerDto>> GetAllAsync(string? keyword = null);
    Task<List<CustomerRentalHistoryDto>> GetCustomerRentalHistoryAsync(int customerId);
    Task<ServiceResult<CustomerDto>> CreateAsync(CustomerDto dto);
    Task<ServiceResult<CustomerDto>> UpdateAsync(CustomerDto dto);
    Task<ServiceResult> DeleteAsync(int customerId);
}
