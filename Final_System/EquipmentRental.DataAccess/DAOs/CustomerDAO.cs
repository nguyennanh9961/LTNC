// [DATAACCESS] [ASYNC] [CN3] DAO thao tác bảng Customers & truy vấn lịch sử thuê nối 4 bảng
using EquipmentRental.DataAccess.Data;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.DataAccess.DAOs;

public class CustomerDAO(RentalDbContext db) : ICustomerDAO // Nhận RentalDbContext Scoped từ DI [DI]
{
    public Task<List<Customer>> GetAllAsync(string? keyword = null) // Lấy khách hàng kèm RentalOrders để đếm tổng đơn & đơn đang thuê
    {
        IQueryable<Customer> q = db.Customers.AsNoTracking().Include(c => c.RentalOrders); // Query chỉ đọc
        if (!string.IsNullOrWhiteSpace(keyword)) // Chỉ lọc khi có từ khóa
        {
            string kw = keyword.Trim().ToLower(); // Chuẩn hóa chữ thường
            q = q.Where(c => c.FullName.ToLower().Contains(kw) || c.Phone.Contains(kw) || c.IdentityCard.Contains(kw)); // Tìm theo tên/SĐT/CCCD
        }
        return q.OrderByDescending(c => c.CreatedAt).ToListAsync(); // Khách mới nhất lên đầu
    }

    public Task<Customer?> GetByIdAsync(int id) => // Có tracking để Update/Delete
        db.Customers.FirstOrDefaultAsync(c => c.CustomerId == id);

    public Task<bool> ExistsByPhoneAsync(string phone, int? excludeId = null) => // Check trùng SĐT (bỏ qua chính nó khi Sửa)
        db.Customers.AnyAsync(c => c.Phone == phone.Trim() && (!excludeId.HasValue || c.CustomerId != excludeId));

    public Task<bool> ExistsByIdentityCardAsync(string idCard, int? excludeId = null) => // Check trùng CCCD (bỏ qua chính nó khi Sửa)
        db.Customers.AnyAsync(c => c.IdentityCard == idCard.Trim() && (!excludeId.HasValue || c.CustomerId != excludeId));

    public Task<bool> HasRentalOrdersAsync(int id) => // Chặn xóa khách hàng đã từng lập phiếu thuê
        db.RentalOrders.AnyAsync(o => o.CustomerId == id);

    public Task<List<RentalOrder>> GetRentalHistoryAsync(int customerId) => // Truy vấn đa bảng 4 thực thể: Customers -> RentalOrders -> Details -> Equipments
        db.RentalOrders.AsNoTracking()
            .Where(o => o.CustomerId == customerId) // Lọc theo khách đang chọn
            .Include(o => o.Customer) // JOIN bảng Customers
            .Include(o => o.RentalOrderDetails).ThenInclude(d => d.Equipment) // JOIN bảng RentalOrderDetails rồi Equipments
            .OrderByDescending(o => o.RentDate).ToListAsync(); // Đơn gần nhất lên đầu

    public async Task AddAsync(Customer customer) => await db.Customers.AddAsync(customer); // Đưa khách hàng mới vào DbContext
    public void Update(Customer customer) => db.Customers.Update(customer); // Đánh dấu sửa
    public void Delete(Customer customer) => db.Customers.Remove(customer); // Đánh dấu xóa
    public Task<int> SaveChangesAsync() => db.SaveChangesAsync(); // Lưu xuống SQL Server
}
