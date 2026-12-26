// [BUSINESS] [ASYNC] [CN1] [CN2] [CN4] Hợp đồng nghiệp vụ quản lý & tra cứu Thiết bị
using EquipmentRental.Business.DTOs;

namespace EquipmentRental.Business.Interfaces;

public interface IEquipmentService
{
    Task<List<EquipmentDto>> GetAvailableEquipmentsAsync(EquipmentFilterDto filter); // Tra cứu/lọc thiết bị đa tiêu chí
    Task<ServiceResult<EquipmentDto>> CreateAsync(EquipmentDto dto); // Thêm thiết bị (validate mã/giá/cọc/tồn/trạng thái)
    Task<ServiceResult<EquipmentDto>> UpdateAsync(EquipmentDto dto); // Cập nhật thiết bị
    Task<ServiceResult> DeleteAsync(int equipmentId); // Xóa thiết bị (chặn nếu đang thuê hoặc có lịch sử)
}
