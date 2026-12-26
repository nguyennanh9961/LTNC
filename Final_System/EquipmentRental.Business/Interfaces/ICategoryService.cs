// [BUSINESS] [ASYNC] [CN2] Hợp đồng nghiệp vụ quản lý Danh mục thiết bị
using EquipmentRental.Business.DTOs;

namespace EquipmentRental.Business.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllAsync(); // Lấy danh sách danh mục kèm số lượng thiết bị
    Task<ServiceResult<CategoryDto>> CreateAsync(CategoryDto dto); // Thêm danh mục mới (validate trống/độ dài/trùng)
    Task<ServiceResult<CategoryDto>> UpdateAsync(CategoryDto dto); // Sửa danh mục
    Task<ServiceResult> DeleteAsync(int categoryId); // Xóa danh mục (chặn nếu còn thiết bị)
}
