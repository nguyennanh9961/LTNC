using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquipmentRental.DataAccess.Entities;

/// <summary>
/// Thực thể Giao dịch thanh toán / đặt cọc / hoàn cọc gắn với Phiếu thuê.
/// </summary>
[Table("Payments")]
public class Payment
{
    [Key]
    public int PaymentId { get; set; }

    [Required]
    public int RentalOrderId { get; set; }

    public DateTime PaymentDate { get; set; } = DateTime.Now;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    /// <summary>
    /// Loại giao dịch: "Đặt cọc", "Thanh toán", "Hoàn cọc".
    /// </summary>
    [Required]
    [StringLength(30)]
    public string PaymentType { get; set; } = "Đặt cọc";

    /// <summary>
    /// Phương thức thanh toán: "Tiền mặt", "Chuyển khoản".
    /// </summary>
    [Required]
    [StringLength(30)]
    public string PaymentMethod { get; set; } = "Tiền mặt";

    [StringLength(300)]
    public string? Note { get; set; }

    [ForeignKey(nameof(RentalOrderId))]
    public virtual RentalOrder? RentalOrder { get; set; }
}
