using EquipmentRental.DataAccess.Data;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.DataAccess.DAOs;

public class RentalOrderDAO : IRentalOrderDAO
{
    private readonly RentalDbContext _context;

    public RentalOrderDAO(RentalDbContext context)
    {
        _context = context;
    }

    public Task<List<RentalOrder>> GetAllWithDetailsAsync()
    {
        return _context.RentalOrders
            .AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.RentalOrderDetails)
                .ThenInclude(d => d.Equipment)
            .Include(o => o.Payments)
            .OrderByDescending(o => o.RentDate)
            .ToListAsync();
    }

    public Task<List<RentalOrder>> GetActiveOrdersAsync(string? keyword = null, string? status = null)
    {
        IQueryable<RentalOrder> query = _context.RentalOrders
            .AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.RentalOrderDetails)
                .ThenInclude(d => d.Equipment)
            .Where(o => o.Status != "Đã trả");

        if (!string.IsNullOrWhiteSpace(status) && status != "Tất cả")
        {
            if (status == "Quá hạn")
            {
                DateTime today = DateTime.Today;
                query = query.Where(o => o.Status == "Quá hạn" || o.ExpectedReturnDate.Date < today);
            }
            else if (status == "Đang thuê")
            {
                DateTime today = DateTime.Today;
                query = query.Where(o => o.Status == "Đang thuê" && o.ExpectedReturnDate.Date >= today);
            }
            else
            {
                query = query.Where(o => o.Status == status);
            }
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string kw = keyword.Trim().ToLower();
            query = query.Where(o =>
                o.OrderCode.ToLower().Contains(kw) ||
                (o.Customer != null && (o.Customer.FullName.ToLower().Contains(kw) || o.Customer.Phone.Contains(kw))));
        }

        return query.OrderBy(o => o.ExpectedReturnDate).ToListAsync();
    }

    public Task<RentalOrder?> GetByIdWithDetailsAsync(int rentalOrderId)
    {
        return _context.RentalOrders
            .Include(o => o.Customer)
            .Include(o => o.RentalOrderDetails)
                .ThenInclude(d => d.Equipment)
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.RentalOrderId == rentalOrderId);
    }

    public Task<List<RentalOrder>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate)
    {
        DateTime start = fromDate.Date;
        DateTime end = toDate.Date.AddDays(1).AddTicks(-1);

        return _context.RentalOrders
            .AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.RentalOrderDetails)
                .ThenInclude(d => d.Equipment)
            .Where(o => o.RentDate >= start && o.RentDate <= end)
            .OrderByDescending(o => o.RentDate)
            .ToListAsync();
    }

    public Task<List<RentalOrder>> GetOverdueOrdersAsync(DateTime asOfDate)
    {
        DateTime cutoff = asOfDate.Date;
        return _context.RentalOrders
            .AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.RentalOrderDetails)
                .ThenInclude(d => d.Equipment)
            .Where(o => o.Status != "Đã trả" && (o.ExpectedReturnDate.Date < cutoff || o.Status == "Quá hạn"))
            .OrderBy(o => o.ExpectedReturnDate)
            .ToListAsync();
    }

    public Task<bool> ExistsByOrderCodeAsync(string orderCode)
    {
        string normalized = orderCode.Trim().ToLower();
        return _context.RentalOrders.AnyAsync(o => o.OrderCode.ToLower() == normalized);
    }

    public Task<int> CountByDatePrefixAsync(string datePrefix)
    {
        return _context.RentalOrders.CountAsync(o => o.OrderCode.StartsWith(datePrefix));
    }

    public async Task AddAsync(RentalOrder order)
    {
        await _context.RentalOrders.AddAsync(order);
    }

    public void Update(RentalOrder order)
    {
        _context.RentalOrders.Update(order);
    }

    public Task<int> SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}
