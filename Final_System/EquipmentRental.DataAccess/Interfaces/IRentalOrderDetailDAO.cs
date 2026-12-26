// [DATAACCESS] [ASYNC] [CN5] [CN6] Hợp đồng truy xuất dữ liệu bảng RentalOrderDetails
using EquipmentRental.DataAccess.Entities;

namespace EquipmentRental.DataAccess.Interfaces;

public interface IRentalOrderDetailDAO
{
    Task<List<RentalOrderDetail>> GetByOrderIdAsync(int rentalOrderId); // Lấy các dòng thiết bị thuộc 1 phiếu thuê
    Task<List<RentalOrderDetail>> GetDetailsInDateRangeAsync(DateTime fromDate, DateTime toDate); // Lấy chi tiết thuê theo ngày (Top 10 thiết bị)
    void Update(RentalOrderDetail detail); // Cập nhật phí hư hỏng/ghi chú khi trả (lưu qua UnitOfWork.CommitAsync)
}
