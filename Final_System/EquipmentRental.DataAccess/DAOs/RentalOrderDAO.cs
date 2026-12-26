// [DATAACCESS] [ASYNC] [CN4] [CN5] [CN6] DAO thao tác bảng RentalOrders (Phiếu thuê)
using EquipmentRental.DataAccess.Data;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.DataAccess.DAOs;

public class RentalOrderDAO(RentalDbContext db) : IRentalOrderDAO // Nhận RentalDbContext Scoped từ DI [DI]
{
    public Task<List<RentalOrder>> GetActiveOrdersAsync(string? keyword = null, string? status = null) // Lấy phiếu chưa trả cho CN5 & KPI CN1
    {
        DateTime today = DateTime.Today; // Mốc ngày hiện tại để xét quá hạn
        IQueryable<RentalOrder> q = db.RentalOrders.AsNoTracking()
            .Include(o => o.Customer) // JOIN khách hàng
            .Include(o => o.RentalOrderDetails).ThenInclude(d => d.Equipment) // JOIN chi tiết & tên thiết bị
            .Where(o => o.Status != "Đã trả"); // Chỉ lấy đơn còn mở

        if (!string.IsNullOrWhiteSpace(status) && status != "Tất cả") // Lọc theo trạng thái hiển thị
            q = status switch
            {
                "Quá hạn" => q.Where(o => o.Status == "Quá hạn" || o.ExpectedReturnDate.Date < today), // Hoặc đã trễ ngày hẹn trả
                "Đang thuê" => q.Where(o => o.Status == "Đang thuê" && o.ExpectedReturnDate.Date >= today), // Còn trong hạn
                _ => q.Where(o => o.Status == status)
            };

        if (!string.IsNullOrWhiteSpace(keyword)) // Tìm theo mã phiếu, tên khách hoặc SĐT
        {
            string kw = keyword.Trim().ToLower();
            q = q.Where(o => o.OrderCode.ToLower().Contains(kw) || (o.Customer != null && (o.Customer.FullName.ToLower().Contains(kw) || o.Customer.Phone.Contains(kw))));
        }

        return q.OrderBy(o => o.ExpectedReturnDate).ToListAsync(); // Phiếu sắp/đã quá hạn hiển thị trước
    }

    public Task<RentalOrder?> GetByIdWithDetailsAsync(int id) => // KHÔNG dùng AsNoTracking vì cần sửa trạng thái/TotalAmount khi trả thiết bị
        db.RentalOrders
            .Include(o => o.Customer)
            .Include(o => o.RentalOrderDetails).ThenInclude(d => d.Equipment)
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.RentalOrderId == id);

    public Task<List<RentalOrder>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate) => // Lọc phiếu theo ngày thuê [from, to+1)
        db.RentalOrders.AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.RentalOrderDetails).ThenInclude(d => d.Equipment)
            .Where(o => o.RentDate >= fromDate.Date && o.RentDate < toDate.Date.AddDays(1))
            .OrderByDescending(o => o.RentDate).ToListAsync();

    public Task<List<RentalOrder>> GetOverdueOrdersAsync(DateTime asOfDate) => // Lấy toàn bộ đơn quá hạn tính đến asOfDate (báo cáo CN6)
        db.RentalOrders.AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.RentalOrderDetails).ThenInclude(d => d.Equipment)
            .Where(o => o.Status != "Đã trả" && (o.ExpectedReturnDate.Date < asOfDate.Date || o.Status == "Quá hạn"))
            .OrderBy(o => o.ExpectedReturnDate).ToListAsync();

    public Task<bool> ExistsByOrderCodeAsync(string orderCode) => // Check trùng mã phiếu
        db.RentalOrders.AnyAsync(o => o.OrderCode.ToLower() == orderCode.Trim().ToLower());

    public Task<int> CountByDatePrefixAsync(string datePrefix) => // Đếm số phiếu cùng tiền tố ngày PT-yyyyMMdd-
        db.RentalOrders.CountAsync(o => o.OrderCode.StartsWith(datePrefix));

    public async Task AddAsync(RentalOrder order) => await db.RentalOrders.AddAsync(order); // Thêm phiếu (commit qua UnitOfWork)
    public void Update(RentalOrder order) => db.RentalOrders.Update(order); // Đánh dấu sửa (commit qua UnitOfWork)
}
