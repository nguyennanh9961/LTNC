using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquipmentRental.DataAccess.Entities;

/// <summary>
/// Thực thể Khách hàng thuê thiết bị.
/// </summary>
[Table("Customers")]
public class Customer
{
    [Key]
    public int CustomerId { get; set; }

    [Required]
    [StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string IdentityCard { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Address { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public virtual ICollection<RentalOrder> RentalOrders { get; set; } = new List<RentalOrder>();
}
