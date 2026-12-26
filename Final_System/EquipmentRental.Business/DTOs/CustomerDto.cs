// [BUSINESS] [CN3] [CN4] DTO Khách hàng & lịch sử thuê đa bảng
namespace EquipmentRental.Business.DTOs;

public class CustomerDto // DTO hiển thị và thêm/sửa khách hàng
{
    public int CustomerId { get; set; } // ID khách hàng
    public string FullName { get; set; } = ""; // Họ tên đầy đủ
    public string Phone { get; set; } = ""; // Số điện thoại (9-15 chữ số)
    public string IdentityCard { get; set; } = ""; // Số CCCD/CMND (9-15 chữ số)
    public string? Address { get; set; } // Địa chỉ
    public DateTime CreatedAt { get; set; } // Ngày tạo hồ sơ
    public int TotalOrders { get; set; } // Tổng số phiếu thuê đã từng lập
    public int ActiveOrders { get; set; } // Số phiếu chưa trả
}

public class CustomerRentalHistoryDto // DTO dòng lịch sử thuê nối 4 bảng (đổ vào dgvRentalHistory)
{
    public int RentalOrderId { get; set; } // ID phiếu thuê
    public string OrderCode { get; set; } = ""; // Mã phiếu thuê
    public DateTime RentDate { get; set; } // Ngày thuê
    public DateTime ExpectedReturnDate { get; set; } // Ngày hẹn trả
    public DateTime? ActualReturnDate { get; set; } // Ngày trả thực tế (null nếu chưa trả)
    public string EquipmentSummary { get; set; } = ""; // Chuỗi tóm tắt thiết bị VD: "Sony FX3 x1, Gimbal x1"
    public int TotalItems { get; set; } // Tổng số lượng thiết bị trong đơn
    public decimal TotalDeposit { get; set; } // Tiền cọc đã thu
    public decimal TotalAmount { get; set; } // Tổng tiền thuê đã chốt
    public string Status { get; set; } = ""; // Trạng thái hiển thị ("Đang thuê" | "Quá hạn" | "Đã trả")
}
