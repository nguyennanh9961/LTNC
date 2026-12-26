// [DATAACCESS] [CN4] [CN5] [CN6] Entity ánh xạ bảng RentalOrderDetails (Chi tiết N-N giữa Phiếu thuê và Thiết bị)
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquipmentRental.DataAccess.Entities;

[Table("RentalOrderDetails")] // Tên bảng trong SQL Server
public class RentalOrderDetail
{
    [Key] public int DetailId { get; set; } // Khóa chính tự tăng (PK)
    [Required] public int RentalOrderId { get; set; } // Khóa ngoại trỏ sang RentalOrders (FK)
    [Required] public int EquipmentId { get; set; } // Khóa ngoại trỏ sang Equipments (FK)
    [Range(1, int.MaxValue)] public int Quantity { get; set; } // Số lượng thuê của dòng thiết bị (Check: > 0)
    [Column(TypeName = "decimal(18,2)")] public decimal UnitDailyRate { get; set; } // Giá thuê/ngày chốt tại thời điểm lập phiếu
    [Column(TypeName = "decimal(18,2)")] public decimal UnitDeposit { get; set; } // Tiền cọc/cái chốt tại thời điểm lập phiếu
    [Column(TypeName = "decimal(18,2)")] public decimal DamageFee { get; set; } // Phí hư hỏng nhập khi khách trả thiết bị (mặc định 0)
    [StringLength(300)] public string? Note { get; set; } // Ghi chú tình trạng thiết bị (cho phép null)
    [ForeignKey(nameof(RentalOrderId))] public virtual RentalOrder? RentalOrder { get; set; } // Phiếu thuê cha (Navigation N-1)
    [ForeignKey(nameof(EquipmentId))] public virtual Equipment? Equipment { get; set; } // Thiết bị được thuê (Navigation N-1)
}
