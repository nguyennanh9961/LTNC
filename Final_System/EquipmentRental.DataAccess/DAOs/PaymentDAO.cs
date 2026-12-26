// [DATAACCESS] [ASYNC] [CN5] [CN6] DAO thao tác bảng Payments (đọc lịch sử & ghi mới trong Transaction)
using EquipmentRental.DataAccess.Data;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.DataAccess.DAOs;

public class PaymentDAO(RentalDbContext db) : IPaymentDAO // Nhận RentalDbContext Scoped từ DI [DI]
{
    public Task<List<Payment>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate) => // Lọc [00:00 fromDate, 00:00 ngày kế toDate)
        db.Payments.AsNoTracking()
            .Include(p => p.RentalOrder).ThenInclude(o => o!.Customer) // JOIN phiếu thuê & khách hàng để hiển thị báo cáo CN6
            .Where(p => p.PaymentDate >= fromDate.Date && p.PaymentDate < toDate.Date.AddDays(1)) // Bao trọn cả ngày toDate
            .OrderByDescending(p => p.PaymentDate).ToListAsync(); // Giao dịch mới nhất lên đầu

    public async Task AddAsync(Payment payment) => await db.Payments.AddAsync(payment); // Ghi payment (được commit chung với Transaction qua UnitOfWork)
}
