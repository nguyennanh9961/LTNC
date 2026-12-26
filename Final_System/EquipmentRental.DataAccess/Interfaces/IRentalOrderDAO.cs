// [DATAACCESS] [ASYNC] [CN4] [CN5] [CN6] Hợp đồng truy xuất dữ liệu bảng RentalOrders
using EquipmentRental.DataAccess.Entities;

namespace EquipmentRental.DataAccess.Interfaces;

public interface IRentalOrderDAO
{
    Task<List<RentalOrder>> GetActiveOrdersAsync(string? keyword = null, string? status = null); // Lấy phiếu chưa trả (Đang thuê / Quá hạn)
    Task<RentalOrder?> GetByIdWithDetailsAsync(int rentalOrderId); // Lấy phiếu đầy đủ chi tiết & khách (có tracking để tất toán)
    Task<List<RentalOrder>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate); // Lấy phiếu theo khoảng ngày thuê (báo cáo)
    Task<List<RentalOrder>> GetOverdueOrdersAsync(DateTime asOfDate); // Lấy danh sách phiếu quá hạn tính đến ngày asOfDate
    Task<bool> ExistsByOrderCodeAsync(string orderCode); // Kiểm tra trùng mã phiếu thuê
    Task<int> CountByDatePrefixAsync(string datePrefix); // Đếm số phiếu trong ngày để sinh mã PT-yyyyMMdd-xxx
    Task AddAsync(RentalOrder order); // Thêm phiếu thuê (lưu qua UnitOfWork.CommitAsync)
    void Update(RentalOrder order); // Cập nhật phiếu thuê (lưu qua UnitOfWork.CommitAsync)
}
