using EquipmentRental.Business.DTOs;

namespace EquipmentRental.Business.Interfaces;

public interface IPaymentService
{
    Task<List<PaymentViewDto>> GetPaymentsByOrderAsync(int rentalOrderId);
    Task<List<PaymentViewDto>> GetPaymentsByDateRangeAsync(DateTime fromDate, DateTime toDate);
}
