using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;

namespace EquipmentRental.Business.Services;

public class EquipmentService : IEquipmentService
{
    private static readonly string[] AllowedStatuses = ["Sẵn sàng", "Bảo trì", "Ngưng dùng"];

    private readonly IEquipmentDAO _equipmentDao;
    private readonly ICategoryDAO _categoryDao;

    public EquipmentService(IEquipmentDAO equipmentDao, ICategoryDAO categoryDao)
    {
        _equipmentDao = equipmentDao;
        _categoryDao = categoryDao;
    }

    public async Task<List<EquipmentDto>> GetAllAsync()
    {
        List<Equipment> items = await _equipmentDao.GetAllWithCategoryAsync();
        return items.Select(MapToDto).ToList();
    }

    public async Task<List<EquipmentDto>> GetAvailableEquipmentsAsync(EquipmentFilterDto filter)
    {
        List<Equipment> items = await _equipmentDao.GetAvailableAsync(
            filter.Keyword,
            filter.CategoryId,
            filter.MinDailyRate,
            filter.MaxDailyRate,
            filter.OnlyAvailable);

        return items.Select(MapToDto).ToList();
    }

    public async Task<ServiceResult<EquipmentDto>> CreateAsync(EquipmentDto dto)
    {
        Dictionary<string, string> errors = await ValidateEquipmentAsync(dto, isUpdate: false);
        if (errors.Count > 0)
        {
            return ServiceResult<EquipmentDto>.Fail(errors.Values.First(), errors);
        }

        var entity = new Equipment
        {
            CategoryId = dto.CategoryId,
            Code = dto.Code.Trim().ToUpperInvariant(),
            Name = dto.Name.Trim(),
            DailyRate = dto.DailyRate,
            DepositAmount = dto.DepositAmount,
            TotalQty = dto.TotalQty,
            AvailableQty = dto.AvailableQty,
            Status = dto.Status.Trim()
        };

        await _equipmentDao.AddAsync(entity);
        await _equipmentDao.SaveChangesAsync();

        Equipment? created = await _equipmentDao.GetByIdAsync(entity.EquipmentId);
        return ServiceResult<EquipmentDto>.Ok(
            created != null ? MapToDto(created) : dto,
            "Thêm thiết bị thành công.");
    }

    public async Task<ServiceResult<EquipmentDto>> UpdateAsync(EquipmentDto dto)
    {
        Equipment? existing = await _equipmentDao.GetByIdAsync(dto.EquipmentId);
        if (existing == null)
        {
            return ServiceResult<EquipmentDto>.Fail("Không tìm thấy thiết bị cần cập nhật.");
        }

        Dictionary<string, string> errors = await ValidateEquipmentAsync(dto, isUpdate: true);
        if (errors.Count > 0)
        {
            return ServiceResult<EquipmentDto>.Fail(errors.Values.First(), errors);
        }

        existing.CategoryId = dto.CategoryId;
        existing.Code = dto.Code.Trim().ToUpperInvariant();
        existing.Name = dto.Name.Trim();
        existing.DailyRate = dto.DailyRate;
        existing.DepositAmount = dto.DepositAmount;
        existing.TotalQty = dto.TotalQty;
        existing.AvailableQty = dto.AvailableQty;
        existing.Status = dto.Status.Trim();

        _equipmentDao.Update(existing);
        await _equipmentDao.SaveChangesAsync();

        Equipment? updated = await _equipmentDao.GetByIdAsync(existing.EquipmentId);
        return ServiceResult<EquipmentDto>.Ok(
            updated != null ? MapToDto(updated) : dto,
            "Cập nhật thiết bị thành công.");
    }

    public async Task<ServiceResult> DeleteAsync(int equipmentId)
    {
        Equipment? existing = await _equipmentDao.GetByIdAsync(equipmentId);
        if (existing == null)
        {
            return ServiceResult.Fail("Không tìm thấy thiết bị cần xóa.");
        }

        if (await _equipmentDao.IsUsedInActiveRentalAsync(equipmentId))
        {
            return ServiceResult.Fail("Không thể xóa thiết bị vì đang nằm trong phiếu thuê chưa trả.");
        }

        if (await _equipmentDao.HasRentalHistoryAsync(equipmentId))
        {
            return ServiceResult.Fail("Thiết bị đã có lịch sử thuê. Vui lòng chuyển trạng thái sang 'Ngưng dùng' thay vì xóa.");
        }

        _equipmentDao.Delete(existing);
        await _equipmentDao.SaveChangesAsync();
        return ServiceResult.Ok("Đã xóa thiết bị thành công.");
    }

    private async Task<Dictionary<string, string>> ValidateEquipmentAsync(EquipmentDto dto, bool isUpdate)
    {
        var errors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (dto.CategoryId <= 0 || await _categoryDao.GetByIdAsync(dto.CategoryId) == null)
        {
            errors["CategoryId"] = "Vui lòng chọn danh mục hợp lệ.";
        }

        string code = (dto.Code ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(code))
        {
            errors["Code"] = "Mã thiết bị không được để trống.";
        }
        else if (code.Length > 50)
        {
            errors["Code"] = "Mã thiết bị tối đa 50 ký tự.";
        }
        else if (await _equipmentDao.ExistsByCodeAsync(code, isUpdate ? dto.EquipmentId : null))
        {
            errors["Code"] = "Mã thiết bị đã tồn tại.";
        }

        string name = (dto.Name ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(name))
        {
            errors["Name"] = "Tên thiết bị không được để trống.";
        }
        else if (name.Length > 150)
        {
            errors["Name"] = "Tên thiết bị tối đa 150 ký tự.";
        }

        if (dto.DailyRate < 0)
        {
            errors["DailyRate"] = "Giá thuê ngày phải lớn hơn hoặc bằng 0.";
        }

        if (dto.DepositAmount < 0)
        {
            errors["DepositAmount"] = "Tiền cọc phải lớn hơn hoặc bằng 0.";
        }

        if (dto.TotalQty < 0)
        {
            errors["TotalQty"] = "Tổng số lượng phải lớn hơn hoặc bằng 0.";
        }

        if (dto.AvailableQty < 0 || dto.AvailableQty > dto.TotalQty)
        {
            errors["AvailableQty"] = "Số lượng khả dụng phải từ 0 đến Tổng số lượng.";
        }

        if (string.IsNullOrWhiteSpace(dto.Status) || !AllowedStatuses.Contains(dto.Status.Trim()))
        {
            errors["Status"] = "Trạng thái phải là 'Sẵn sàng', 'Bảo trì' hoặc 'Ngưng dùng'.";
        }

        return errors;
    }

    private static EquipmentDto MapToDto(Equipment e)
    {
        return new EquipmentDto
        {
            EquipmentId = e.EquipmentId,
            CategoryId = e.CategoryId,
            CategoryName = e.Category?.CategoryName ?? string.Empty,
            Code = e.Code,
            Name = e.Name,
            DailyRate = e.DailyRate,
            DepositAmount = e.DepositAmount,
            TotalQty = e.TotalQty,
            AvailableQty = e.AvailableQty,
            Status = e.Status
        };
    }
}
