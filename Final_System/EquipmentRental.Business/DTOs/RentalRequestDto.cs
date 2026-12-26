// [BUSINESS] [CN4] DTO yêu cầu lập phiếu thuê mới (UI frmCreateRental -> RentalService.CreateRentalAsync)
namespace EquipmentRental.Business.DTOs;

public class RentalRequestDto // Thông tin chung của phiếu thuê cần tạo
{
    public string OrderCode { get; set; } = ""; // Mã phiếu (nếu rỗng Service sẽ tự sinh PT-yyyyMMdd-xxx)
    public int CustomerId { get; set; } // ID khách hàng thuê
    public DateTime RentDate { get; set; } = DateTime.Now; // Ngày bắt đầu thuê
    public DateTime ExpectedReturnDate { get; set; } = DateTime.Now.AddDays(1); // Ngày hẹn trả
    public string PaymentMethod { get; set; } = "Tiền mặt"; // Hình thức thu cọc
    public string? PaymentNote { get; set; } // Ghi chú phiếu thu cọc
    public List<RentalRequestItemDto> Items { get; set; } = []; // Danh sách thiết bị trong giỏ
}

public class RentalRequestItemDto // Từng dòng thiết bị khách muốn thuê
{
    public int EquipmentId { get; set; } // ID thiết bị
    public int Quantity { get; set; } // Số lượng thuê (> 0)
    public string? Note { get; set; } // Ghi chú kèm theo thiết bị
}
