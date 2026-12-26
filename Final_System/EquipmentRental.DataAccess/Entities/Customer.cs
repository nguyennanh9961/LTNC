// [DATAACCESS] [CN3] Entity ánh xạ bảng Customers (Khách hàng thuê thiết bị, quan hệ 1-N với RentalOrders)
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquipmentRental.DataAccess.Entities;

[Table("Customers")] // Tên bảng trong SQL Server
public class Customer
{
    [Key] public int CustomerId { get; set; } // Khóa chính tự tăng (PK)
    [Required, StringLength(120)] public string FullName { get; set; } = ""; // Họ tên khách hàng (bắt buộc, tối đa 120 ký tự)
    [Required, StringLength(20)] public string Phone { get; set; } = ""; // Số điện thoại (bắt buộc, Unique, 9-15 chữ số)
    [Required, StringLength(20)] public string IdentityCard { get; set; } = ""; // Số CCCD/CMND (bắt buộc, Unique, 9-15 chữ số)
    [StringLength(250)] public string? Address { get; set; } // Địa chỉ liên hệ (cho phép null, tối đa 250 ký tự)
    public DateTime CreatedAt { get; set; } = DateTime.Now; // Ngày tạo hồ sơ khách hàng
    public virtual ICollection<RentalOrder> RentalOrders { get; set; } = []; // Các phiếu thuê của khách hàng (Navigation 1-N)
}
