// [DATAACCESS] [ASYNC] [CN1] [CN2] [CN4] [CN5] Hợp đồng truy xuất dữ liệu bảng Equipments
using EquipmentRental.DataAccess.Entities;

namespace EquipmentRental.DataAccess.Interfaces;

public interface IEquipmentDAO
{
    Task<List<Equipment>> GetAllWithCategoryAsync(); // Lấy toàn bộ thiết bị kèm Category (dùng cho KPI Dashboard)
    Task<List<Equipment>> GetAvailableAsync(string? keyword = null, int? categoryId = null, decimal? minRate = null, decimal? maxRate = null, bool onlyAvailable = true); // Lọc thiết bị đa tiêu chí
    Task<Equipment?> GetByIdAsync(int equipmentId); // Lấy thiết bị theo ID (có tracking để sửa/xóa)
    Task<List<Equipment>> GetByIdsAsync(IEnumerable<int> equipmentIds); // Lấy lô thiết bị theo danh sách ID (dùng khi trừ/hoàn kho)
    Task<bool> ExistsByCodeAsync(string code, int? excludeEquipmentId = null); // Kiểm tra trùng mã thiết bị
    Task<bool> IsUsedInActiveRentalAsync(int equipmentId); // Kiểm tra có đang nằm trong phiếu chưa trả không
    Task<bool> HasRentalHistoryAsync(int equipmentId); // Kiểm tra đã từng được thuê chưa (chặn xóa)
    Task AddAsync(Equipment equipment); // Thêm thiết bị mới
    void Update(Equipment equipment); // Cập nhật thiết bị / tồn kho
    void Delete(Equipment equipment); // Xóa thiết bị
    Task<int> SaveChangesAsync(); // Lưu thay đổi xuống SQL Server
}
