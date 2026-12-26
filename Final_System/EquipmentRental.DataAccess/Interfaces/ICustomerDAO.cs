// [DATAACCESS] [ASYNC] [CN3] Hợp đồng truy xuất dữ liệu bảng Customers và lịch sử thuê đa bảng
using EquipmentRental.DataAccess.Entities;

namespace EquipmentRental.DataAccess.Interfaces;

public interface ICustomerDAO
{
    Task<List<Customer>> GetAllAsync(string? keyword = null); // Tìm kiếm/lấy danh sách khách hàng
    Task<Customer?> GetByIdAsync(int customerId); // Tìm khách hàng theo ID (có tracking để sửa/xóa)
    Task<bool> ExistsByPhoneAsync(string phone, int? excludeCustomerId = null); // Kiểm tra trùng SĐT
    Task<bool> ExistsByIdentityCardAsync(string identityCard, int? excludeCustomerId = null); // Kiểm tra trùng CCCD/CMND
    Task<bool> HasRentalOrdersAsync(int customerId); // Kiểm tra khách đã có phiếu thuê chưa (chặn xóa)
    Task<List<RentalOrder>> GetRentalHistoryAsync(int customerId); // Lấy lịch sử thuê nối 4 bảng
    Task AddAsync(Customer customer); // Thêm khách hàng mới
    void Update(Customer customer); // Cập nhật thông tin khách hàng
    void Delete(Customer customer); // Xóa khách hàng
    Task<int> SaveChangesAsync(); // Lưu thay đổi xuống SQL Server
}
