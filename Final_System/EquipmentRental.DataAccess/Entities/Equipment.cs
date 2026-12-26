// [DATAACCESS] [CN1] [CN2] [CN4] [CN5] Entity ánh xạ bảng Equipments (Thiết bị cho thuê & tồn kho)
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquipmentRental.DataAccess.Entities;

[Table("Equipments")] // Tên bảng trong SQL Server
public class Equipment
{
    [Key] public int EquipmentId { get; set; } // Khóa chính tự tăng (PK)
    [Required] public int CategoryId { get; set; } // Khóa ngoại trỏ sang bảng Categories (FK)
    [Required, StringLength(50)] public string Code { get; set; } = ""; // Mã thiết bị (bắt buộc, Unique, viết hoa)
    [Required, StringLength(150)] public string Name { get; set; } = ""; // Tên thiết bị (bắt buộc, tối đa 150 ký tự)
    [Column(TypeName = "decimal(18,2)")] public decimal DailyRate { get; set; } // Đơn giá thuê theo ngày (VNĐ)
    [Column(TypeName = "decimal(18,2)")] public decimal DepositAmount { get; set; } // Tiền cọc trên 1 đơn vị thiết bị (VNĐ)
    public int TotalQty { get; set; } // Tổng số lượng thiết bị sở hữu (Check: >= 0)
    public int AvailableQty { get; set; } // Số lượng còn rảnh để cho thuê (Check: 0 <= AvailableQty <= TotalQty)
    [Required, StringLength(30)] public string Status { get; set; } = "Sẵn sàng"; // Trạng thái: "Sẵn sàng" | "Bảo trì" | "Ngưng dùng"
    [ForeignKey(nameof(CategoryId))] public virtual Category? Category { get; set; } // Danh mục cha (Navigation N-1)
    public virtual ICollection<RentalOrderDetail> RentalOrderDetails { get; set; } = []; // Các dòng chi tiết phiếu thuê chứa thiết bị này (1-N)
}
