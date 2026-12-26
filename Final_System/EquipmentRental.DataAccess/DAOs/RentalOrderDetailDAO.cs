// [DATAACCESS] [ASYNC] [CN5] [CN6] DAO thao tác bảng RentalOrderDetails (Chi tiết phiếu thuê)
using EquipmentRental.DataAccess.Data;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.DataAccess.DAOs;

public class RentalOrderDetailDAO(RentalDbContext db) : IRentalOrderDetailDAO // Nhận RentalDbContext Scoped từ DI [DI]
{
    public Task<List<RentalOrderDetail>> GetByOrderIdAsync(int rentalOrderId) => // Lấy các dòng thiết bị của 1 phiếu (chỉ đọc để đổ lưới CN5)
        db.RentalOrderDetails.AsNoTracking()
            .Include(d => d.Equipment).ThenInclude(e => e!.Category) // JOIN thiết bị và danh mục
            .Where(d => d.RentalOrderId == rentalOrderId).ToListAsync();

    public Task<List<RentalOrderDetail>> GetDetailsInDateRangeAsync(DateTime fromDate, DateTime toDate) => // Lấy chi tiết thuê để thống kê Top 10 thiết bị (CN6)
        db.RentalOrderDetails.AsNoTracking()
            .Include(d => d.RentalOrder) // JOIN phiếu thuê để lấy ngày thuê/trả
            .Include(d => d.Equipment).ThenInclude(e => e!.Category) // JOIN thiết bị & danh mục
            .Where(d => d.RentalOrder != null && d.RentalOrder.RentDate >= fromDate.Date && d.RentalOrder.RentDate < toDate.Date.AddDays(1))
            .ToListAsync();

    public void Update(RentalOrderDetail detail) => db.RentalOrderDetails.Update(detail); // Cập nhật DamageFee/Note (commit qua UnitOfWork)
}
