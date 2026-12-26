// [BUSINESS] [VALIDATION] [ASYNC] [CN1] [CN2] [CN4] Xử lý nghiệp vụ tra cứu & CRUD Thiết bị
using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;

namespace EquipmentRental.Business.Services;

public class EquipmentService(IEquipmentDAO equipmentDao, ICategoryDAO categoryDao) : IEquipmentService // Nhận 2 DAO từ DI [DI]
{
    private static readonly string[] AllowedStatuses = ["Sẵn sàng", "Bảo trì", "Ngưng dùng"]; // Tập trạng thái thiết bị hợp lệ

    // --- Tra cứu/lọc thiết bị đa tiêu chí (dùng ở CN1 Dashboard, CN2 quản lý, CN4 chọn thiết bị) ---
    public async Task<List<EquipmentDto>> GetAvailableEquipmentsAsync(EquipmentFilterDto f) =>
        (await equipmentDao.GetAvailableAsync(f.Keyword, f.CategoryId, f.MinDailyRate, f.MaxDailyRate, f.OnlyAvailable))
            .Select(e => new EquipmentDto
            {
                EquipmentId = e.EquipmentId,
                CategoryId = e.CategoryId,
                CategoryName = e.Category?.CategoryName ?? "", // Tên danh mục từ Include
                Code = e.Code,
                Name = e.Name,
                DailyRate = e.DailyRate,
                DepositAmount = e.DepositAmount,
                TotalQty = e.TotalQty,
                AvailableQty = e.AvailableQty,
                Status = e.Status
            }).ToList();

    // --- Thêm thiết bị mới ---
    public async Task<ServiceResult<EquipmentDto>> CreateAsync(EquipmentDto dto)
    {
        var errors = await ValidateAsync(dto, null); // Validate tất cả ràng buộc nghiệp vụ
        if (errors.Count > 0) return ServiceResult<EquipmentDto>.Fail(errors.Values.First(), errors);

        var entity = new Equipment(); // Khởi tạo entity mới
        ApplyDto(entity, dto); // Đổ dữ liệu đã chuẩn hóa (Code in hoa, Trim)
        await equipmentDao.AddAsync(entity); // Đưa vào ChangeTracker
        await equipmentDao.SaveChangesAsync(); // Lưu xuống SQL (sinh EquipmentId)

        dto.EquipmentId = entity.EquipmentId; // Gán ID mới trả về UI (không cần query lại DB)
        return ServiceResult<EquipmentDto>.Ok(dto, "Thêm thiết bị thành công.");
    }

    // --- Cập nhật thiết bị ---
    public async Task<ServiceResult<EquipmentDto>> UpdateAsync(EquipmentDto dto)
    {
        Equipment? existing = await equipmentDao.GetByIdAsync(dto.EquipmentId); // Lấy entity có tracking
        if (existing == null) return ServiceResult<EquipmentDto>.Fail("Không tìm thấy thiết bị cần cập nhật.");

        var errors = await ValidateAsync(dto, dto.EquipmentId); // Check trùng mã nhưng bỏ qua chính nó
        if (errors.Count > 0) return ServiceResult<EquipmentDto>.Fail(errors.Values.First(), errors);

        ApplyDto(existing, dto); // Ghi đè thông tin mới
        equipmentDao.Update(existing); // Đánh dấu sửa
        await equipmentDao.SaveChangesAsync(); // Lưu xuống SQL
        return ServiceResult<EquipmentDto>.Ok(dto, "Cập nhật thiết bị thành công.");
    }

    // --- Xóa thiết bị (chặn nếu đang thuê hoặc đã có lịch sử thuê) ---
    public async Task<ServiceResult> DeleteAsync(int equipmentId)
    {
        Equipment? existing = await equipmentDao.GetByIdAsync(equipmentId);
        if (existing == null) return ServiceResult.Fail("Không tìm thấy thiết bị cần xóa.");
        if (await equipmentDao.IsUsedInActiveRentalAsync(equipmentId)) // Đang nằm trong đơn chưa trả
            return ServiceResult.Fail("Không thể xóa thiết bị vì đang nằm trong phiếu thuê chưa trả.");
        if (await equipmentDao.HasRentalHistoryAsync(equipmentId)) // Đã từng thuê trong quá khứ (Restrict FK)
            return ServiceResult.Fail("Thiết bị đã có lịch sử thuê. Vui lòng chuyển trạng thái sang 'Ngưng dùng' thay vì xóa.");

        equipmentDao.Delete(existing); // Đánh dấu xóa
        await equipmentDao.SaveChangesAsync(); // Thực thi DELETE
        return ServiceResult.Ok("Đã xóa thiết bị thành công.");
    }

    // --- [VALIDATION] Kiểm tra danh mục, mã, tên, giá, cọc, tồn kho và trạng thái ---
    private async Task<Dictionary<string, string>> ValidateAsync(EquipmentDto dto, int? excludeId)
    {
        var errors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); // Map lỗi theo tên field
        string code = (dto.Code ?? "").Trim(), name = (dto.Name ?? "").Trim();

        if (dto.CategoryId <= 0 || await categoryDao.GetByIdAsync(dto.CategoryId) == null) // Danh mục phải tồn tại
            errors["CategoryId"] = "Vui lòng chọn danh mục hợp lệ.";

        if (code.Length == 0) errors["Code"] = "Mã thiết bị không được để trống.";
        else if (code.Length > 50) errors["Code"] = "Mã thiết bị tối đa 50 ký tự.";
        else if (await equipmentDao.ExistsByCodeAsync(code, excludeId)) errors["Code"] = "Mã thiết bị đã tồn tại."; // Check Unique Code

        if (name.Length == 0) errors["Name"] = "Tên thiết bị không được để trống.";
        else if (name.Length > 150) errors["Name"] = "Tên thiết bị tối đa 150 ký tự.";

        if (dto.DailyRate < 0) errors["DailyRate"] = "Giá thuê ngày phải lớn hơn hoặc bằng 0.";
        if (dto.DepositAmount < 0) errors["DepositAmount"] = "Tiền cọc phải lớn hơn hoặc bằng 0.";
        if (dto.TotalQty < 0) errors["TotalQty"] = "Tổng số lượng phải lớn hơn hoặc bằng 0.";
        if (dto.AvailableQty < 0 || dto.AvailableQty > dto.TotalQty) errors["AvailableQty"] = "Số lượng khả dụng phải từ 0 đến Tổng số lượng."; // Khớp Check Constraint DB
        if (string.IsNullOrWhiteSpace(dto.Status) || !AllowedStatuses.Contains(dto.Status.Trim())) // Chỉ chấp nhận 3 trạng thái chuẩn
            errors["Status"] = "Trạng thái phải là 'Sẵn sàng', 'Bảo trì' hoặc 'Ngưng dùng'.";

        return errors;
    }

    private static void ApplyDto(Equipment e, EquipmentDto d) // Sao chép & chuẩn hóa từ DTO -> Entity
    {
        e.CategoryId = d.CategoryId;
        e.Code = d.Code.Trim().ToUpperInvariant(); // Mã thiết bị luôn viết hoa
        e.Name = d.Name.Trim();
        e.DailyRate = d.DailyRate;
        e.DepositAmount = d.DepositAmount;
        e.TotalQty = d.TotalQty;
        e.AvailableQty = d.AvailableQty;
        e.Status = d.Status.Trim();
    }
}
