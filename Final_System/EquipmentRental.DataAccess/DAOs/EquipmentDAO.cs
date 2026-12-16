using EquipmentRental.DataAccess.Data;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.DataAccess.DAOs;

public class EquipmentDAO : IEquipmentDAO
{
    private readonly RentalDbContext _context;

    public EquipmentDAO(RentalDbContext context)
    {
        _context = context;
    }

    public Task<List<Equipment>> GetAllWithCategoryAsync()
    {
        return _context.Equipments
            .AsNoTracking()
            .Include(e => e.Category)
            .OrderBy(e => e.Code)
            .ToListAsync();
    }

    public Task<List<Equipment>> GetAvailableAsync(
        string? keyword = null,
        int? categoryId = null,
        decimal? minRate = null,
        decimal? maxRate = null,
        bool onlyAvailable = true)
    {
        IQueryable<Equipment> query = _context.Equipments
            .AsNoTracking()
            .Include(e => e.Category);

        if (onlyAvailable)
        {
            query = query.Where(e => e.Status == "Sẵn sàng" && e.AvailableQty > 0);
        }

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(e => e.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string kw = keyword.Trim().ToLower();
            query = query.Where(e =>
                e.Code.ToLower().Contains(kw) ||
                e.Name.ToLower().Contains(kw) ||
                (e.Category != null && e.Category.CategoryName.ToLower().Contains(kw)));
        }

        if (minRate.HasValue)
        {
            query = query.Where(e => e.DailyRate >= minRate.Value);
        }

        if (maxRate.HasValue && maxRate.Value > 0)
        {
            query = query.Where(e => e.DailyRate <= maxRate.Value);
        }

        return query.OrderBy(e => e.Name).ToListAsync();
    }

    public Task<Equipment?> GetByIdAsync(int equipmentId)
    {
        return _context.Equipments
            .Include(e => e.Category)
            .FirstOrDefaultAsync(e => e.EquipmentId == equipmentId);
    }

    public Task<List<Equipment>> GetByIdsAsync(IEnumerable<int> equipmentIds)
    {
        List<int> ids = equipmentIds.Distinct().ToList();
        return _context.Equipments
            .Where(e => ids.Contains(e.EquipmentId))
            .ToListAsync();
    }

    public Task<bool> ExistsByCodeAsync(string code, int? excludeEquipmentId = null)
    {
        string normalized = code.Trim().ToLower();
        return _context.Equipments.AnyAsync(e =>
            e.Code.ToLower() == normalized &&
            (!excludeEquipmentId.HasValue || e.EquipmentId != excludeEquipmentId.Value));
    }

    public Task<bool> IsUsedInActiveRentalAsync(int equipmentId)
    {
        return _context.RentalOrderDetails.AnyAsync(d =>
            d.EquipmentId == equipmentId &&
            d.RentalOrder != null &&
            d.RentalOrder.Status != "Đã trả");
    }

    public Task<bool> HasRentalHistoryAsync(int equipmentId)
    {
        return _context.RentalOrderDetails.AnyAsync(d => d.EquipmentId == equipmentId);
    }

    public async Task AddAsync(Equipment equipment)
    {
        await _context.Equipments.AddAsync(equipment);
    }

    public void Update(Equipment equipment)
    {
        _context.Equipments.Update(equipment);
    }

    public void Delete(Equipment equipment)
    {
        _context.Equipments.Remove(equipment);
    }

    public Task<int> SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}
