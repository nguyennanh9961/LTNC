// [DATAACCESS] [ASYNC] [CN1] [CN2] [CN4] [CN5] DAO thao tác bảng Equipments & lọc đa tiêu chí
using EquipmentRental.DataAccess.Data;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.DataAccess.DAOs;

public class EquipmentDAO(RentalDbContext db) : IEquipmentDAO // Nhận RentalDbContext Scoped từ DI [DI]
{
    public Task<List<Equipment>> GetAllWithCategoryAsync() => // AsNoTracking + Include Category cho thẻ KPI Dashboard
        db.Equipments.AsNoTracking().Include(e => e.Category).OrderBy(e => e.Code).ToListAsync();

    public Task<List<Equipment>> GetAvailableAsync(string? keyword = null, int? categoryId = null, decimal? minRate = null, decimal? maxRate = null, bool onlyAvailable = true)
    {
        IQueryable<Equipment> q = db.Equipments.AsNoTracking().Include(e => e.Category); // Khởi tạo truy vấn chỉ đọc kèm danh mục
        if (onlyAvailable) q = q.Where(e => e.Status == "Sẵn sàng" && e.AvailableQty > 0); // Chỉ lấy thiết bị cho thuê được
        if (categoryId > 0) q = q.Where(e => e.CategoryId == categoryId); // Lọc theo danh mục
        if (!string.IsNullOrWhiteSpace(keyword)) // Lọc từ khóa theo Mã, Tên hoặc Tên danh mục
        {
            string kw = keyword.Trim().ToLower();
            q = q.Where(e => e.Code.ToLower().Contains(kw) || e.Name.ToLower().Contains(kw) || (e.Category != null && e.Category.CategoryName.ToLower().Contains(kw)));
        }
        if (minRate.HasValue) q = q.Where(e => e.DailyRate >= minRate); // Lọc giá thuê tối thiểu
        if (maxRate > 0) q = q.Where(e => e.DailyRate <= maxRate); // Lọc giá thuê tối đa (0 = không giới hạn)
        return q.OrderBy(e => e.Name).ToListAsync(); // Sắp xếp A-Z và thực thi SQL async
    }

    public Task<Equipment?> GetByIdAsync(int id) => // Giữ tracking để Update/Delete
        db.Equipments.Include(e => e.Category).FirstOrDefaultAsync(e => e.EquipmentId == id);

    public Task<List<Equipment>> GetByIdsAsync(IEnumerable<int> ids) // Lấy nhiều thiết bị trong 1 query (giữ tracking để trừ/cộng kho trong Transaction)
    {
        List<int> list = ids.Distinct().ToList(); // Loại trùng ID trước khi chạy SQL IN (...)
        return db.Equipments.Where(e => list.Contains(e.EquipmentId)).ToListAsync();
    }

    public Task<bool> ExistsByCodeAsync(string code, int? excludeId = null) => // Check trùng mã thiết bị (bỏ qua chính nó khi Sửa)
        db.Equipments.AnyAsync(e => e.Code.ToLower() == code.Trim().ToLower() && (!excludeId.HasValue || e.EquipmentId != excludeId));

    public Task<bool> IsUsedInActiveRentalAsync(int id) => // Thiết bị có đang nằm trong phiếu chưa trả không
        db.RentalOrderDetails.AnyAsync(d => d.EquipmentId == id && d.RentalOrder != null && d.RentalOrder.Status != "Đã trả");

    public Task<bool> HasRentalHistoryAsync(int id) => // Thiết bị đã từng xuất hiện trong lịch sử thuê chưa
        db.RentalOrderDetails.AnyAsync(d => d.EquipmentId == id);

    public async Task AddAsync(Equipment equipment) => await db.Equipments.AddAsync(equipment); // Đưa thiết bị mới vào DbContext
    public void Update(Equipment equipment) => db.Equipments.Update(equipment); // Đánh dấu sửa
    public void Delete(Equipment equipment) => db.Equipments.Remove(equipment); // Đánh dấu xóa
    public Task<int> SaveChangesAsync() => db.SaveChangesAsync(); // Lưu xuống SQL Server
}
