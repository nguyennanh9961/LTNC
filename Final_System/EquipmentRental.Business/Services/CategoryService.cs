// [BUSINESS] [VALIDATION] [ASYNC] [CN2] Xử lý nghiệp vụ CRUD Danh mục thiết bị
using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;

namespace EquipmentRental.Business.Services;

public class CategoryService(ICategoryDAO categoryDao) : ICategoryService // Nhận DAO từ DI [DI]
{
    public async Task<List<CategoryDto>> GetAllAsync() => // Chuyển Entity -> DTO kèm đếm số thiết bị thuộc danh mục
        (await categoryDao.GetAllAsync())
            .Select(c => new CategoryDto { CategoryId = c.CategoryId, CategoryName = c.CategoryName, Description = c.Description, EquipmentCount = c.Equipments.Count })
            .ToList();

    // --- Thêm danh mục mới ---
    public async Task<ServiceResult<CategoryDto>> CreateAsync(CategoryDto dto)
    {
        if (await ValidateNameAsync(dto.CategoryName) is { } err) // Kiểm tra rỗng, độ dài và trùng tên
            return ServiceResult<CategoryDto>.FailField("CategoryName", err); // Trả lỗi gắn vào txtCatName

        var entity = new Category { CategoryName = dto.CategoryName.Trim(), Description = NullIfBlank(dto.Description) }; // Tạo entity sạch khoảng trắng
        await categoryDao.AddAsync(entity); // Đưa vào ChangeTracker
        await categoryDao.SaveChangesAsync(); // Lưu xuống SQL (tự sinh CategoryId)

        dto.CategoryId = entity.CategoryId; dto.CategoryName = entity.CategoryName; dto.Description = entity.Description; // Đồng bộ DTO trả về
        return ServiceResult<CategoryDto>.Ok(dto, "Thêm danh mục thành công.");
    }

    // --- Cập nhật danh mục ---
    public async Task<ServiceResult<CategoryDto>> UpdateAsync(CategoryDto dto)
    {
        Category? existing = await categoryDao.GetByIdAsync(dto.CategoryId); // Lấy entity có tracking
        if (existing == null) return ServiceResult<CategoryDto>.Fail("Không tìm thấy danh mục cần cập nhật.");
        if (await ValidateNameAsync(dto.CategoryName, dto.CategoryId) is { } err) // Check trùng nhưng bỏ qua chính nó
            return ServiceResult<CategoryDto>.FailField("CategoryName", err);

        existing.CategoryName = dto.CategoryName.Trim(); // Cập nhật tên mới
        existing.Description = NullIfBlank(dto.Description); // Cập nhật mô tả
        categoryDao.Update(existing); // Đánh dấu sửa
        await categoryDao.SaveChangesAsync(); // Lưu xuống SQL

        dto.CategoryName = existing.CategoryName; dto.Description = existing.Description; // Đồng bộ DTO trả về
        return ServiceResult<CategoryDto>.Ok(dto, "Cập nhật danh mục thành công.");
    }

    // --- Xóa danh mục (chặn nếu còn thiết bị) ---
    public async Task<ServiceResult> DeleteAsync(int categoryId)
    {
        Category? existing = await categoryDao.GetByIdAsync(categoryId); // Tìm danh mục cần xóa
        if (existing == null) return ServiceResult.Fail("Không tìm thấy danh mục cần xóa.");
        if (await categoryDao.HasEquipmentsAsync(categoryId)) // Bảo vệ toàn vẹn dữ liệu (Restrict FK)
            return ServiceResult.Fail("Không thể xóa danh mục đang có thiết bị. Vui lòng chuyển hoặc xóa thiết bị trước.");

        categoryDao.Delete(existing); // Đánh dấu xóa
        await categoryDao.SaveChangesAsync(); // Thực thi DELETE
        return ServiceResult.Ok("Đã xóa danh mục thành công.");
    }

    // --- Helper kiểm tra tên danh mục dùng chung cho Create & Update ---
    private async Task<string?> ValidateNameAsync(string? rawName, int? excludeId = null)
    {
        string name = (rawName ?? "").Trim(); // Chuẩn hóa chuỗi đầu vào
        if (name.Length == 0) return "Tên danh mục không được để trống."; // Bắt buộc nhập
        if (name.Length > 100) return "Tên danh mục tối đa 100 ký tự."; // Khớp StringLength(100)
        return await categoryDao.ExistsByNameAsync(name, excludeId) ? "Tên danh mục đã tồn tại trong hệ thống." : null; // Chống trùng Unique
    }

    private static string? NullIfBlank(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim(); // Chuỗi rỗng -> null cho DB sạch
}
