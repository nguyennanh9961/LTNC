using EquipmentRental.DataAccess.Data;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.DataAccess.DAOs;

public class CustomerDAO : ICustomerDAO
{
    private readonly RentalDbContext _context;

    public CustomerDAO(RentalDbContext context)
    {
        _context = context;
    }

    public Task<List<Customer>> GetAllAsync(string? keyword = null)
    {
        IQueryable<Customer> query = _context.Customers
            .AsNoTracking()
            .Include(c => c.RentalOrders);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string kw = keyword.Trim().ToLower();
            query = query.Where(c =>
                c.FullName.ToLower().Contains(kw) ||
                c.Phone.Contains(kw) ||
                c.IdentityCard.Contains(kw));
        }

        return query.OrderByDescending(c => c.CreatedAt).ToListAsync();
    }

    public Task<Customer?> GetByIdAsync(int customerId)
    {
        return _context.Customers.FirstOrDefaultAsync(c => c.CustomerId == customerId);
    }

    public Task<bool> ExistsByPhoneAsync(string phone, int? excludeCustomerId = null)
    {
        string normalized = phone.Trim();
        return _context.Customers.AnyAsync(c =>
            c.Phone == normalized &&
            (!excludeCustomerId.HasValue || c.CustomerId != excludeCustomerId.Value));
    }

    public Task<bool> ExistsByIdentityCardAsync(string identityCard, int? excludeCustomerId = null)
    {
        string normalized = identityCard.Trim();
        return _context.Customers.AnyAsync(c =>
            c.IdentityCard == normalized &&
            (!excludeCustomerId.HasValue || c.CustomerId != excludeCustomerId.Value));
    }

    public Task<bool> HasRentalOrdersAsync(int customerId)
    {
        return _context.RentalOrders.AnyAsync(o => o.CustomerId == customerId);
    }

    public Task<List<RentalOrder>> GetRentalHistoryAsync(int customerId)
    {
        // Truy vấn đa bảng: Customers -> RentalOrders -> RentalOrderDetails -> Equipments
        return _context.RentalOrders
            .AsNoTracking()
            .Where(o => o.CustomerId == customerId)
            .Include(o => o.Customer)
            .Include(o => o.RentalOrderDetails)
                .ThenInclude(d => d.Equipment)
            .OrderByDescending(o => o.RentDate)
            .ToListAsync();
    }

    public async Task AddAsync(Customer customer)
    {
        await _context.Customers.AddAsync(customer);
    }

    public void Update(Customer customer)
    {
        _context.Customers.Update(customer);
    }

    public void Delete(Customer customer)
    {
        _context.Customers.Remove(customer);
    }

    public Task<int> SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}
