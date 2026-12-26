// [DATAACCESS] [CN3] [CN4] [CN5] [CN6] Entity ánh xạ bảng RentalOrders (Phiếu thuê thiết bị)
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquipmentRental.DataAccess.Entities;

[Table("RentalOrders")] // Tên bảng trong SQL Server
public class RentalOrder
{
    [Key] public int RentalOrderId { get; set; } // Khóa chính tự tăng (PK)
    [Required] public int CustomerId { get; set; } // Khóa ngoại trỏ sang khách hàng Customers (FK)
    [Required, StringLength(30)] public string OrderCode { get; set; } = ""; // Mã phiếu thuê dạng PT-yyyyMMdd-xxx (Unique)
    public DateTime RentDate { get; set; } // Ngày bắt đầu thuê
    public DateTime ExpectedReturnDate { get; set; } // Ngày hẹn trả (dùng tính quá hạn)
    public DateTime? ActualReturnDate { get; set; } // Ngày trả thực tế (null nếu chưa trả)
    [Column(TypeName = "decimal(18,2)")] public decimal TotalDeposit { get; set; } // Tổng tiền cọc đã thu lúc lập phiếu
    [Column(TypeName = "decimal(18,2)")] public decimal TotalAmount { get; set; } // Tổng chi phí thuê cuối cùng (chốt lúc trả)
    [Required, StringLength(30)] public string Status { get; set; } = "Đang thuê"; // Trạng thái: "Đang thuê" | "Đã trả" | "Quá hạn"
    [ForeignKey(nameof(CustomerId))] public virtual Customer? Customer { get; set; } // Khách hàng thuê (Navigation N-1)
    public virtual ICollection<RentalOrderDetail> RentalOrderDetails { get; set; } = []; // Chi tiết thiết bị thuê (Navigation 1-N)
    public virtual ICollection<Payment> Payments { get; set; } = []; // Lịch sử thanh toán/cọc/hoàn cọc (Navigation 1-N)
}
