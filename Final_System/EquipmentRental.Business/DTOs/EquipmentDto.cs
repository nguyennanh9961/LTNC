// [BUSINESS] [CN1] [CN2] [CN4] DTO Thiết bị & bộ lọc tìm kiếm đa tiêu chí
namespace EquipmentRental.Business.DTOs;

public class EquipmentDto // DTO hiển thị và thêm/sửa thiết bị (tên property khớp DataPropertyName trong Designer)
{
    public int EquipmentId { get; set; } // Mã định danh thiết bị
    public int CategoryId { get; set; } // ID danh mục cha
    public string CategoryName { get; set; } = ""; // Tên danh mục (lấy từ Include Category)
    public string Code { get; set; } = ""; // Mã thiết bị (VD: CAM-FX3)
    public string Name { get; set; } = ""; // Tên thiết bị
    public decimal DailyRate { get; set; } // Giá thuê mỗi ngày
    public decimal DepositAmount { get; set; } // Tiền cọc mỗi đơn vị
    public int TotalQty { get; set; } // Tổng số lượng sở hữu
    public int AvailableQty { get; set; } // Số lượng còn khả dụng
    public string Status { get; set; } = "Sẵn sàng"; // Trạng thái hoạt động
}

public class EquipmentFilterDto // Tiêu chí lọc thiết bị ở Dashboard CN1, CN2, CN4
{
    public string? Keyword { get; set; } // Từ khóa tìm theo mã, tên hoặc danh mục
    public int? CategoryId { get; set; } // Lọc theo danh mục (null = tất cả)
    public decimal? MinDailyRate { get; set; } // Giá thuê tối thiểu
    public decimal? MaxDailyRate { get; set; } // Giá thuê tối đa
    public bool OnlyAvailable { get; set; } = true; // true = chỉ hiện thiết bị "Sẵn sàng" và tồn > 0
}
