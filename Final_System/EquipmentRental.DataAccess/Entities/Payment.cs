// [DATAACCESS] [CN4] [CN5] [CN6] Entity ánh xạ bảng Payments (Giao dịch đặt cọc / thanh toán / hoàn cọc)
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquipmentRental.DataAccess.Entities;

[Table("Payments")] // Tên bảng trong SQL Server
public class Payment
{
    [Key] public int PaymentId { get; set; } // Khóa chính tự tăng (PK)
    [Required] public int RentalOrderId { get; set; } // Khóa ngoại trỏ sang phiếu thuê RentalOrders (FK)
    public DateTime PaymentDate { get; set; } = DateTime.Now; // Thời điểm phát sinh giao dịch
    [Column(TypeName = "decimal(18,2)")] public decimal Amount { get; set; } // Số tiền giao dịch (luôn >= 0, phân biệt thu/hoàn bằng PaymentType)
    [Required, StringLength(30)] public string PaymentType { get; set; } = "Đặt cọc"; // Loại: "Đặt cọc" | "Thanh toán" | "Hoàn cọc"
    [Required, StringLength(30)] public string PaymentMethod { get; set; } = "Tiền mặt"; // Hình thức: "Tiền mặt" | "Chuyển khoản"
    [StringLength(300)] public string? Note { get; set; } // Ghi chú giao dịch (cho phép null)
    [ForeignKey(nameof(RentalOrderId))] public virtual RentalOrder? RentalOrder { get; set; } // Phiếu thuê liên kết (Navigation N-1)
}
