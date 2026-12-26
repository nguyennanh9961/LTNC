// [BUSINESS] [ASYNC] [CN1] [CN6] Tổng hợp KPI Dashboard & Báo cáo doanh thu / cảnh báo đơn quá hạn / Top 10 thiết bị
using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;

namespace EquipmentRental.Business.Services;

public class ReportService( // Nhận 4 DAO từ DI [DI]
    IEquipmentDAO equipmentDao,
    IRentalOrderDAO orderDao,
    IRentalOrderDetailDAO detailDao,
    IPaymentDAO paymentDao) : IReportService
{
    // --- [CN1] Số liệu cho 4 thẻ KPI trên trang chủ frmMain ---
    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
    {
        DateTime today = DateTime.Today;
        var equipments = await equipmentDao.GetAllWithCategoryAsync(); // Lấy toàn bộ thiết bị
        var active = await orderDao.GetActiveOrdersAsync(); // Lấy đơn chưa trả
        var monthOrders = await orderDao.GetByDateRangeAsync(new DateTime(today.Year, today.Month, 1), today); // Đơn trong tháng hiện tại

        return new DashboardSummaryDto
        {
            AvailableEquipmentTypes = equipments.Count(e => e.Status == "Sẵn sàng" && e.AvailableQty > 0), // Số loại sẵn sàng cho thuê
            TotalAvailableUnits = equipments.Where(e => e.Status == "Sẵn sàng").Sum(e => e.AvailableQty), // Tổng số chiếc khả dụng
            ActiveOrderCount = active.Count, // Tổng số đơn đang mở
            OverdueOrderCount = active.Count(o => o.Status == "Quá hạn" || o.ExpectedReturnDate.Date < today), // Số đơn trễ hạn
            MonthlyRevenue = monthOrders.Where(o => o.Status == "Đã trả").Sum(o => o.TotalAmount) // Doanh thu các đơn đã trả trong tháng
        };
    }

    // --- [CN6] Tổng hợp báo cáo theo khoảng ngày [fromDate, toDate] ---
    public async Task<RevenueReportDto> GetRevenueReportAsync(DateTime fromDate, DateTime toDate)
    {
        DateTime start = fromDate.Date, end = toDate.Date < start ? start : toDate.Date, today = DateTime.Today; // Chuẩn hóa start <= end
        var orders = await orderDao.GetByDateRangeAsync(start, end); // Phiếu thuê trong kỳ
        var overdue = await orderDao.GetOverdueOrdersAsync(today); // Toàn bộ đơn quá hạn hiện tại (không bị cắt theo kỳ lọc)
        var details = await detailDao.GetDetailsInDateRangeAsync(start, end); // Chi tiết thuê để tính Top 10
        var payments = await paymentDao.GetByDateRangeAsync(start, end); // Giao dịch thu/hoàn trong kỳ

        // Gom nhóm theo thiết bị để xếp hạng Top 10 được thuê nhiều nhất
        var topEquipments = details
            .GroupBy(d => (d.EquipmentId, Code: d.Equipment?.Code ?? "", Name: d.Equipment?.Name ?? "Không xác định", Category: d.Equipment?.Category?.CategoryName ?? ""))
            .Select(g => new TopEquipmentDto
            {
                EquipmentId = g.Key.EquipmentId,
                EquipmentCode = g.Key.Code,
                EquipmentName = g.Key.Name,
                CategoryName = g.Key.Category,
                RentalCount = g.Select(x => x.RentalOrderId).Distinct().Count(), // Số phiếu thuê khác nhau
                TotalQuantityRented = g.Sum(x => x.Quantity), // Tổng số lượng đã thuê
                EstimatedRevenue = g.Sum(d => // Ước tính doanh thu = SL * ĐơnGiá * Ngày + Phí hư hỏng
                {
                    RentalOrder? o = d.RentalOrder;
                    int days = Math.Max(1, ((o?.ActualReturnDate ?? o?.ExpectedReturnDate ?? today).Date - (o?.RentDate ?? today).Date).Days);
                    return d.Quantity * d.UnitDailyRate * days + d.DamageFee;
                })
            })
            .OrderByDescending(x => x.TotalQuantityRented).ThenByDescending(x => x.EstimatedRevenue) // Ưu tiên SL thuê, sau đó doanh thu
            .Take(10).ToList(); // Chỉ lấy Top 10

        return new RevenueReportDto
        {
            FromDate = start,
            ToDate = end,
            TotalRevenue = orders.Where(o => o.Status == "Đã trả").Sum(o => o.TotalAmount), // Doanh thu thực tế (đơn đã trả)
            TotalDepositCollected = payments.Where(p => p.PaymentType == "Đặt cọc").Sum(p => p.Amount), // Tổng cọc thu
            TotalDepositRefunded = payments.Where(p => p.PaymentType == "Hoàn cọc").Sum(p => p.Amount), // Tổng cọc hoàn
            TotalOrdersInRange = orders.Count,
            ActiveOrderCount = orders.Count(o => o.Status != "Đã trả"),
            CompletedOrderCount = orders.Count(o => o.Status == "Đã trả"),
            OverdueOrderCount = overdue.Count,
            TopEquipments = topEquipments,
            OverdueOrders = overdue.Select(o => new OverdueOrderDto // Danh sách cảnh báo đơn quá hạn
            {
                RentalOrderId = o.RentalOrderId,
                OrderCode = o.OrderCode,
                CustomerName = o.Customer?.FullName ?? "",
                CustomerPhone = o.Customer?.Phone ?? "",
                RentDate = o.RentDate,
                ExpectedReturnDate = o.ExpectedReturnDate,
                DaysOverdue = Math.Max(1, (today - o.ExpectedReturnDate.Date).Days), // Số ngày trễ
                TotalDeposit = o.TotalDeposit,
                EquipmentSummary = string.Join(", ", o.RentalOrderDetails.Select(d => $"{d.Equipment?.Name ?? "Thiết bị"} x{d.Quantity}"))
            }).ToList(),
            Payments = payments.Select(p => new PaymentViewDto // Lịch sử thanh toán/cọc/hoàn cọc
            {
                PaymentId = p.PaymentId,
                RentalOrderId = p.RentalOrderId,
                OrderCode = p.RentalOrder?.OrderCode ?? "",
                CustomerName = p.RentalOrder?.Customer?.FullName ?? "",
                PaymentDate = p.PaymentDate,
                Amount = p.Amount,
                PaymentType = p.PaymentType,
                PaymentMethod = p.PaymentMethod,
                Note = p.Note
            }).ToList()
        };
    }
}
