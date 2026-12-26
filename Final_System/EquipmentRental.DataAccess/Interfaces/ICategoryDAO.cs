// [DATAACCESS] [ASYNC] [CN2] Hợp đồng truy xuất dữ liệu bảng Categories
using EquipmentRental.DataAccess.Entities;

namespace EquipmentRental.DataAccess.Interfaces;

public interface ICategoryDAO
{
    Task<List<Category>> GetAllAsync(); // Lấy toàn bộ danh mục (kèm số lượng thiết bị)
    Task<Category?> GetByIdAsync(int categoryId); // Tìm danh mục theo khóa chính (có tracking để sửa/xóa)
    Task<bool> ExistsByNameAsync(string categoryName, int? excludeCategoryId = null); // Kiểm tra trùng tên danh mục
    Task<bool> HasEquipmentsAsync(int categoryId); // Kiểm tra danh mục còn chứa thiết bị không (chặn xóa)
    Task AddAsync(Category category); // Thêm danh mục mới vào ChangeTracker
    void Update(Category category); // Đánh dấu cập nhật danh mục
    void Delete(Category category); // Đánh dấu xóa danh mục
    Task<int> SaveChangesAsync(); // Lưu thay đổi xuống SQL Server
}
