using EquipmentRental.DataAccess.Data;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.DataAccess.DAOs;

public class RentalOrderDetailDAO : IRentalOrderDetailDAO
{
    private readonly RentalDbContext _context;

    public RentalOrderDetailDAO(RentalDbContext context)
    {
        _context = context;
    }

    public Task<List<RentalOrderDetail>> GetByOrderIdAsync(int rentalOrderId)
    {
        return _context.RentalOrderDetails
            .AsNoTracking()
            .Include(d => d.Equipment)
                .ThenInclude(e => e!.Category)
            .Where(d => d.RentalOrderId == rentalOrderId)
            .ToListAsync();
    }

    public Task<List<RentalOrderDetail>> GetDetailsInDateRangeAsync(DateTime fromDate, DateTime toDate)
    {
        DateTime start = fromDate.Date;
        DateTime end = toDate.Date.AddDays(1).AddTicks(-1);

        return _context.RentalOrderDetails
            .AsNoTracking()
            .Include(d => d.RentalOrder)
            .Include(d => d.Equipment)
                .ThenInclude(e => e!.Category)
            .Where(d => d.RentalOrder != null && d.RentalOrder.RentDate >= start && d.RentalOrder.RentDate <= end)
            .ToListAsync();
    }

    public async Task AddRangeAsync(IEnumerable<RentalOrderDetail> details)
    {
        await _context.RentalOrderDetails.AddRangeAsync(details);
    }

    public void Update(RentalOrderDetail detail)
    {
        _context.RentalOrderDetails.Update(detail);
    }

    public Task<int> SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}
