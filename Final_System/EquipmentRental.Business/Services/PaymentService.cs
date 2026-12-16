using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;

namespace EquipmentRental.Business.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentDAO _paymentDao;

    public PaymentService(IPaymentDAO paymentDao)
    {
        _paymentDao = paymentDao;
    }

    public async Task<List<PaymentViewDto>> GetPaymentsByOrderAsync(int rentalOrderId)
    {
        List<Payment> payments = await _paymentDao.GetByOrderIdAsync(rentalOrderId);
        return payments.Select(MapToDto).ToList();
    }

    public async Task<List<PaymentViewDto>> GetPaymentsByDateRangeAsync(DateTime fromDate, DateTime toDate)
    {
        List<Payment> payments = await _paymentDao.GetByDateRangeAsync(fromDate, toDate);
        return payments.Select(MapToDto).ToList();
    }

    private static PaymentViewDto MapToDto(Payment p)
    {
        return new PaymentViewDto
        {
            PaymentId = p.PaymentId,
            RentalOrderId = p.RentalOrderId,
            OrderCode = p.RentalOrder?.OrderCode ?? string.Empty,
            CustomerName = p.RentalOrder?.Customer?.FullName ?? string.Empty,
            PaymentDate = p.PaymentDate,
            Amount = p.Amount,
            PaymentType = p.PaymentType,
            PaymentMethod = p.PaymentMethod,
            Note = p.Note
        };
    }
}
