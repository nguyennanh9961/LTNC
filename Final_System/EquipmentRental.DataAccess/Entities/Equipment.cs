using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquipmentRental.DataAccess.Entities;

/// <summary>
/// Thực thể Thiết bị cho thuê, quản lý giá thuê ngày, tiền cọc và tồn kho khả dụng.
/// </summary>
[Table("Equipments")]
public class Equipment
{
    [Key]
    public int EquipmentId { get; set; }

    [Required]
    public int CategoryId { get; set; }

    [Required]
    [StringLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal DailyRate { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal DepositAmount { get; set; }

    public int TotalQty { get; set; }

    public int AvailableQty { get; set; }

    /// <summary>
    /// Trạng thái thiết bị: "Sẵn sàng", "Bảo trì", "Ngưng dùng".
    /// </summary>
    [Required]
    [StringLength(30)]
    public string Status { get; set; } = "Sẵn sàng";

    [ForeignKey(nameof(CategoryId))]
    public virtual Category? Category { get; set; }

    public virtual ICollection<RentalOrderDetail> RentalOrderDetails { get; set; } = new List<RentalOrderDetail>();
}
