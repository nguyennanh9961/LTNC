// [BUSINESS] [TRANSACTION] [ASYNC] [CN4] [CN5] Hợp đồng nghiệp vụ Lập phiếu thuê & Trả thiết bị
using EquipmentRental.Business.DTOs;

namespace EquipmentRental.Business.Interfaces;

public interface IRentalService
{
    Task<string> GenerateNextOrderCodeAsync(); // Tự sinh mã phiếu duy nhất PT-yyyyMMdd-xxx
    Task<List<RentalOrderSummaryDto>> GetActiveOrdersAsync(string? keyword = null, string? status = null); // Lấy phiếu chưa trả
    Task<List<RentalOrderDetailViewDto>> GetOrderDetailsAsync(int rentalOrderId); // Lấy chi tiết thiết bị trong phiếu
    Task<ServiceResult<ReturnCalculationDto>> CalculateReturnPreviewAsync(int rentalOrderId, DateTime actualReturnDate, IEnumerable<ReturnDetailDamageDto> detailDamages); // Tính nháp phí trả/quá hạn/hư hỏng/cọc
    Task<ServiceResult<RentalOrderSummaryDto>> CreateRentalAsync(RentalRequestDto request); // [CN4] Lập phiếu + trừ kho + thu cọc (Transaction 4 bảng)
    Task<ServiceResult<RentalOrderSummaryDto>> ProcessReturnAsync(ReturnRequestDto request); // [CN5] Trả thiết bị + hoàn kho + tất toán (Transaction 4 bảng)
}
