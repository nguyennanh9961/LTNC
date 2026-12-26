// [BUSINESS] [CN1] [CN2] DTO truyền dữ liệu Danh mục thiết bị giữa Business và UI
namespace EquipmentRental.Business.DTOs;

public class CategoryDto
{
    public int CategoryId { get; set; } // Mã danh mục (0 khi thêm mới)
    public string CategoryName { get; set; } = ""; // Tên danh mục hiển thị trên ComboBox/Grid
    public string? Description { get; set; } // Mô tả danh mục
    public int EquipmentCount { get; set; } // Số lượng thiết bị đang thuộc danh mục (đếm từ navigation)
}
