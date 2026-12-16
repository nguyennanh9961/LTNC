using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;

namespace EquipmentRental.Business.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryDAO _categoryDao;

    public CategoryService(ICategoryDAO categoryDao)
    {
        _categoryDao = categoryDao;
    }

    public async Task<List<CategoryDto>> GetAllAsync()
    {
        List<Category> categories = await _categoryDao.GetAllAsync();
        return categories.Select(c => new CategoryDto
        {
            CategoryId = c.CategoryId,
            CategoryName = c.CategoryName,
            Description = c.Description,
            EquipmentCount = c.Equipments.Count
        }).ToList();
    }

    public async Task<ServiceResult<CategoryDto>> CreateAsync(CategoryDto dto)
    {
        string name = (dto.CategoryName ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(name))
        {
            return ServiceResult<CategoryDto>.FailField("CategoryName", "Tên danh mục không được để trống.");
        }

        if (name.Length > 100)
        {
            return ServiceResult<CategoryDto>.FailField("CategoryName", "Tên danh mục tối đa 100 ký tự.");
        }

        if (await _categoryDao.ExistsByNameAsync(name))
        {
            return ServiceResult<CategoryDto>.FailField("CategoryName", "Tên danh mục đã tồn tại trong hệ thống.");
        }

        var entity = new Category
        {
            CategoryName = name,
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim()
        };

        await _categoryDao.AddAsync(entity);
        await _categoryDao.SaveChangesAsync();

        dto.CategoryId = entity.CategoryId;
        dto.CategoryName = entity.CategoryName;
        dto.Description = entity.Description;
        return ServiceResult<CategoryDto>.Ok(dto, "Thêm danh mục thành công.");
    }

    public async Task<ServiceResult<CategoryDto>> UpdateAsync(CategoryDto dto)
    {
        Category? existing = await _categoryDao.GetByIdAsync(dto.CategoryId);
        if (existing == null)
        {
            return ServiceResult<CategoryDto>.Fail("Không tìm thấy danh mục cần cập nhật.");
        }

        string name = (dto.CategoryName ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(name))
        {
            return ServiceResult<CategoryDto>.FailField("CategoryName", "Tên danh mục không được để trống.");
        }

        if (name.Length > 100)
        {
            return ServiceResult<CategoryDto>.FailField("CategoryName", "Tên danh mục tối đa 100 ký tự.");
        }

        if (await _categoryDao.ExistsByNameAsync(name, dto.CategoryId))
        {
            return ServiceResult<CategoryDto>.FailField("CategoryName", "Tên danh mục đã tồn tại trong hệ thống.");
        }

        existing.CategoryName = name;
        existing.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();

        _categoryDao.Update(existing);
        await _categoryDao.SaveChangesAsync();

        dto.CategoryName = existing.CategoryName;
        dto.Description = existing.Description;
        return ServiceResult<CategoryDto>.Ok(dto, "Cập nhật danh mục thành công.");
    }

    public async Task<ServiceResult> DeleteAsync(int categoryId)
    {
        Category? existing = await _categoryDao.GetByIdAsync(categoryId);
        if (existing == null)
        {
            return ServiceResult.Fail("Không tìm thấy danh mục cần xóa.");
        }

        if (await _categoryDao.HasEquipmentsAsync(categoryId))
        {
            return ServiceResult.Fail("Không thể xóa danh mục đang có thiết bị. Vui lòng chuyển hoặc xóa thiết bị trước.");
        }

        _categoryDao.Delete(existing);
        await _categoryDao.SaveChangesAsync();
        return ServiceResult.Ok("Đã xóa danh mục thành công.");
    }
}
