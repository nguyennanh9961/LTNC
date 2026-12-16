using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquipmentRental.DataAccess.Entities;

/// <summary>
/// Thực thể Phiếu thuê thiết bị.
/// </summary>
[Table("RentalOrders")]
public class RentalOrder
{
    [Key]
    public int RentalOrderId { get; set; }

    [Required]
    public int CustomerId { get; set; }

    [Required]
    [StringLength(30)]
    public string OrderCode { get; set; } = string.Empty;

    public DateTime RentDate { get; set; }

    public DateTime ExpectedReturnDate { get; set; }

    public DateTime? ActualReturnDate { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalDeposit { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Trạng thái phiếu thuê: "Đang thuê", "Đã trả", "Quá hạn".
    /// </summary>
    [Required]
    [StringLength(30)]
    public string Status { get; set; } = "Đang thuê";

    [ForeignKey(nameof(CustomerId))]
    public virtual Customer? Customer { get; set; }

    public virtual ICollection<RentalOrderDetail> RentalOrderDetails { get; set; } = new List<RentalOrderDetail>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
