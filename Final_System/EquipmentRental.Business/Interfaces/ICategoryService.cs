using EquipmentRental.Business.DTOs;

namespace EquipmentRental.Business.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllAsync();
    Task<ServiceResult<CategoryDto>> CreateAsync(CategoryDto dto);
    Task<ServiceResult<CategoryDto>> UpdateAsync(CategoryDto dto);
    Task<ServiceResult> DeleteAsync(int categoryId);
}
