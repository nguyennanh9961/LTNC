// [BUSINESS] [CN4] [CN5] [CN6] DTO hiển thị tóm tắt phiếu thuê, chi tiết phiếu và giao dịch thanh toán
namespace EquipmentRental.Business.DTOs;

public class RentalOrderSummaryDto // Dòng tóm tắt phiếu thuê (hiển thị ở dgvActiveOrders)
{
    public int RentalOrderId { get; set; } // ID phiếu thuê
    public string OrderCode { get; set; } = ""; // Mã phiếu thuê
    public int CustomerId { get; set; } // ID khách hàng
    public string CustomerName { get; set; } = ""; // Tên khách hàng
    public string CustomerPhone { get; set; } = ""; // SĐT liên hệ
    public DateTime RentDate { get; set; } // Ngày thuê
    public DateTime ExpectedReturnDate { get; set; } // Ngày hẹn trả
    public DateTime? ActualReturnDate { get; set; } // Ngày trả thực tế
    public decimal TotalDeposit { get; set; } // Tổng tiền cọc
    public decimal TotalAmount { get; set; } // Tổng tiền thanh toán cuối cùng
    public string Status { get; set; } = ""; // Trạng thái hiển thị (tự chuyển "Quá hạn" nếu trễ ngày)
    public int EquipmentLineCount { get; set; } // Số dòng thiết bị trong phiếu
    public string EquipmentSummary { get; set; } = ""; // Chuỗi tóm tắt thiết bị x số lượng
}

public class RentalOrderDetailViewDto // Dòng chi tiết thiết bị trong phiếu (cho phép sửa DamageFee/Note trên lưới CN5)
{
    public int DetailId { get; set; } // ID dòng chi tiết
    public int RentalOrderId { get; set; } // ID phiếu thuê cha
    public int EquipmentId { get; set; } // ID thiết bị
    public string EquipmentCode { get; set; } = ""; // Mã thiết bị
    public string EquipmentName { get; set; } = ""; // Tên thiết bị
    public int Quantity { get; set; } // Số lượng thuê
    public decimal UnitDailyRate { get; set; } // Giá thuê/ngày đã chốt lúc lập phiếu
    public decimal UnitDeposit { get; set; } // Cọc/đơn vị đã chốt
    public decimal DamageFee { get; set; } // Phí hư hỏng (người dùng sửa trực tiếp trên lưới)
    public string? Note { get; set; } // Ghi chú tình trạng (có thể sửa trên lưới)
}

public class PaymentViewDto // Dòng lịch sử thanh toán (đổ vào tab Thanh toán của CN6)
{
    public int PaymentId { get; set; } // ID giao dịch
    public int RentalOrderId { get; set; } // ID phiếu thuê liên quan
    public string OrderCode { get; set; } = ""; // Mã phiếu thuê
    public string CustomerName { get; set; } = ""; // Tên khách hàng
    public DateTime PaymentDate { get; set; } // Thời điểm giao dịch
    public decimal Amount { get; set; } // Số tiền giao dịch
    public string PaymentType { get; set; } = ""; // "Đặt cọc" | "Thanh toán" | "Hoàn cọc"
    public string PaymentMethod { get; set; } = ""; // "Tiền mặt" | "Chuyển khoản"
    public string? Note { get; set; } // Ghi chú
}
