using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquipmentRental.DataAccess.Entities;

/// <summary>
/// Danh mục nhóm thiết bị cho thuê (Quan hệ 1-N với Equipment).
/// </summary>
[Table("Categories")]
public class Category
{
    [Key]
    public int CategoryId { get; set; }

    [Required]
    [StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public virtual ICollection<Equipment> Equipments { get; set; } = new List<Equipment>();
}
