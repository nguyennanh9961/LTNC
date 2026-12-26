// [DATAACCESS] [ASYNC] [CN5] [CN6] Hợp đồng truy xuất dữ liệu bảng Payments
using EquipmentRental.DataAccess.Entities;

namespace EquipmentRental.DataAccess.Interfaces;

public interface IPaymentDAO
{
    Task<List<Payment>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate); // Lấy lịch sử giao dịch theo khoảng ngày (báo cáo CN6)
    Task AddAsync(Payment payment); // Ghi giao dịch mới (lưu qua UnitOfWork.CommitAsync trong Transaction)
}
