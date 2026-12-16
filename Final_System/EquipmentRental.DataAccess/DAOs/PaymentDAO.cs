using EquipmentRental.DataAccess.Data;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.DataAccess.DAOs;

public class PaymentDAO : IPaymentDAO
{
    private readonly RentalDbContext _context;

    public PaymentDAO(RentalDbContext context)
    {
        _context = context;
    }

    public Task<List<Payment>> GetByOrderIdAsync(int rentalOrderId)
    {
        return _context.Payments
            .AsNoTracking()
            .Include(p => p.RentalOrder)
                .ThenInclude(o => o!.Customer)
            .Where(p => p.RentalOrderId == rentalOrderId)
            .OrderByDescending(p => p.PaymentDate)
            .ToListAsync();
    }

    public Task<List<Payment>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate)
    {
        DateTime start = fromDate.Date;
        DateTime end = toDate.Date.AddDays(1).AddTicks(-1);

        return _context.Payments
            .AsNoTracking()
            .Include(p => p.RentalOrder)
                .ThenInclude(o => o!.Customer)
            .Where(p => p.PaymentDate >= start && p.PaymentDate <= end)
            .OrderByDescending(p => p.PaymentDate)
            .ToListAsync();
    }

    public async Task AddAsync(Payment payment)
    {
        await _context.Payments.AddAsync(payment);
    }

    public Task<int> SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}
