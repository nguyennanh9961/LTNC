using EquipmentRental.Business.DTOs;

namespace EquipmentRental.Business.Interfaces;

public interface IEquipmentService
{
    Task<List<EquipmentDto>> GetAllAsync();
    Task<List<EquipmentDto>> GetAvailableEquipmentsAsync(EquipmentFilterDto filter);
    Task<ServiceResult<EquipmentDto>> CreateAsync(EquipmentDto dto);
    Task<ServiceResult<EquipmentDto>> UpdateAsync(EquipmentDto dto);
    Task<ServiceResult> DeleteAsync(int equipmentId);
}
