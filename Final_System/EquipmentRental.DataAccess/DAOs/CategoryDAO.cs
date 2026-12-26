// [DATAACCESS] [ASYNC] [CN2] DAO thao tác bảng Categories qua EF Core
using EquipmentRental.DataAccess.Data;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.DataAccess.DAOs;

public class CategoryDAO(RentalDbContext db) : ICategoryDAO // Nhận RentalDbContext Scoped từ DI [DI]
{
    public Task<List<Category>> GetAllAsync() => // AsNoTracking tăng tốc vì chỉ đọc; Include để đếm EquipmentCount
        db.Categories.AsNoTracking().Include(c => c.Equipments).OrderBy(c => c.CategoryName).ToListAsync();

    public Task<Category?> GetByIdAsync(int id) => // Giữ tracking để EF biết entity cần Update/Delete
        db.Categories.FirstOrDefaultAsync(c => c.CategoryId == id);

    public Task<bool> ExistsByNameAsync(string name, int? excludeId = null) => // So sánh tên không phân biệt hoa/thường; excludeId dùng khi Sửa
        db.Categories.AnyAsync(c => c.CategoryName.ToLower() == name.Trim().ToLower() && (!excludeId.HasValue || c.CategoryId != excludeId));

    public Task<bool> HasEquipmentsAsync(int id) => // Kiểm tra ràng buộc trước khi xóa danh mục
        db.Equipments.AnyAsync(e => e.CategoryId == id);

    public async Task AddAsync(Category category) => await db.Categories.AddAsync(category); // Đưa entity mới vào DbContext
    public void Update(Category category) => db.Categories.Update(category); // Đánh dấu trạng thái Modified
    public void Delete(Category category) => db.Categories.Remove(category); // Đánh dấu trạng thái Deleted
    public Task<int> SaveChangesAsync() => db.SaveChangesAsync(); // Thực thi INSERT/UPDATE/DELETE bất đồng bộ
}
