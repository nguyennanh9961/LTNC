// [DATAACCESS] [CN2] Entity ánh xạ bảng Categories (Danh mục thiết bị, quan hệ 1-N với Equipments)
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquipmentRental.DataAccess.Entities;

[Table("Categories")] // Tên bảng trong SQL Server
public class Category
{
    [Key] public int CategoryId { get; set; } // Khóa chính tự tăng (PK)
    [Required, StringLength(100)] public string CategoryName { get; set; } = ""; // Tên danh mục (bắt buộc, Unique, tối đa 100 ký tự)
    [StringLength(500)] public string? Description { get; set; } // Mô tả thêm (cho phép null, tối đa 500 ký tự)
    public virtual ICollection<Equipment> Equipments { get; set; } = []; // Danh sách thiết bị thuộc danh mục này (Navigation 1-N)
}
