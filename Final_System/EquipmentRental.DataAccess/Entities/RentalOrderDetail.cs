using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquipmentRental.DataAccess.Entities;

/// <summary>
/// Bảng trung gian N-N giữa Phiếu thuê và Thiết bị, lưu đơn giá thời điểm thuê và phí hư hỏng khi trả.
/// </summary>
[Table("RentalOrderDetails")]
public class RentalOrderDetail
{
    [Key]
    public int DetailId { get; set; }

    [Required]
    public int RentalOrderId { get; set; }

    [Required]
    public int EquipmentId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitDailyRate { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitDeposit { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal DamageFee { get; set; } = 0m;

    [StringLength(300)]
    public string? Note { get; set; }

    [ForeignKey(nameof(RentalOrderId))]
    public virtual RentalOrder? RentalOrder { get; set; }

    [ForeignKey(nameof(EquipmentId))]
    public virtual Equipment? Equipment { get; set; }
}
