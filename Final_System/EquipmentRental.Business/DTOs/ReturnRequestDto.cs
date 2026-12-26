// [BUSINESS] [CN5] DTO yêu cầu trả thiết bị & kết quả tính nháp tiền thuê / đối trừ cọc
namespace EquipmentRental.Business.DTOs;

public class ReturnRequestDto // Dữ liệu gửi lên khi bấm Xác nhận trả thiết bị
{
    public int RentalOrderId { get; set; } // ID phiếu thuê cần tất toán
    public DateTime ActualReturnDate { get; set; } = DateTime.Now; // Ngày khách mang trả thực tế
    public string PaymentMethod { get; set; } = "Tiền mặt"; // Hình thức thanh toán thêm / hoàn cọc
    public string? Note { get; set; } // Ghi chú giao dịch tất toán
    public List<ReturnDetailDamageDto> DetailDamages { get; set; } = []; // Phí hư hỏng & ghi chú từng thiết bị
}

public class ReturnDetailDamageDto // Phí hư hỏng nhập trên từng dòng chi tiết
{
    public int DetailId { get; set; } // ID dòng RentalOrderDetail
    public decimal DamageFee { get; set; } // Phí hư hỏng (>= 0)
    public string? Note { get; set; } // Ghi chú tình trạng khi nhận lại
}

public class ReturnCalculationDto // Kết quả tính toán tiền trả (hiển thị banner CN5 & dùng khi Commit)
{
    public int RentalDays { get; set; } // Số ngày tính tiền (tối thiểu 1 ngày)
    public int OverdueDays { get; set; } // Số ngày trễ so với ngày hẹn trả (>= 0)
    public decimal BaseRentalFee { get; set; } // Tiền thuê cơ bản = Σ(SL * ĐơnGiá * NgàyThuê)
    public decimal OverdueFee { get; set; } // Phụ phí trễ hạn = Σ(SL * ĐơnGiá * NgàyTrễ * 50%)
    public decimal TotalDamageFee { get; set; } // Tổng phí hư hỏng của các dòng
    public decimal GrandTotal { get; set; } // Tổng chi phí = Base + Overdue + Damage
    public decimal TotalDeposit { get; set; } // Tiền cọc đã thu lúc lập phiếu
    public decimal NetAmount { get; set; } // Chênh lệch = GrandTotal - TotalDeposit (<0 hoàn cọc, >0 thu thêm)
    public string SettlementType => NetAmount < 0 ? "Hoàn cọc" : "Thanh toán"; // Tự suy loại giao dịch Payment
    public decimal SettlementAmount => Math.Abs(NetAmount); // Số tiền tuyệt đối cần thu thêm hoặc hoàn lại
}
