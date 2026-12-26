// [BUSINESS] [ASYNC] [CN3] Hợp đồng nghiệp vụ quản lý Khách hàng & Lịch sử thuê
using EquipmentRental.Business.DTOs;

namespace EquipmentRental.Business.Interfaces;

public interface ICustomerService
{
    Task<List<CustomerDto>> GetAllAsync(string? keyword = null); // Tìm kiếm/lấy danh sách khách hàng
    Task<List<CustomerRentalHistoryDto>> GetCustomerRentalHistoryAsync(int customerId); // Lịch sử thuê nối 4 bảng
    Task<ServiceResult<CustomerDto>> CreateAsync(CustomerDto dto); // Thêm khách hàng (check Regex & trùng SĐT/CCCD)
    Task<ServiceResult<CustomerDto>> UpdateAsync(CustomerDto dto); // Sửa thông tin khách hàng
    Task<ServiceResult> DeleteAsync(int customerId); // Xóa khách hàng (chặn nếu đã có phiếu thuê)
}
