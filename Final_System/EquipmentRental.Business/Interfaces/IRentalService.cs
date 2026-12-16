using EquipmentRental.Business.DTOs;

namespace EquipmentRental.Business.Interfaces;

public interface IRentalService
{
    Task<string> GenerateNextOrderCodeAsync();
    Task<List<RentalOrderSummaryDto>> GetActiveOrdersAsync(string? keyword = null, string? status = null);
    Task<List<RentalOrderDetailViewDto>> GetOrderDetailsAsync(int rentalOrderId);
    Task<ServiceResult<ReturnCalculationDto>> CalculateReturnPreviewAsync(
        int rentalOrderId,
        DateTime actualReturnDate,
        IEnumerable<ReturnDetailDamageDto> detailDamages);
    Task<ServiceResult<RentalOrderSummaryDto>> CreateRentalAsync(RentalRequestDto request);
    Task<ServiceResult<RentalOrderSummaryDto>> ProcessReturnAsync(ReturnRequestDto request);
}
