using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;

namespace EquipmentRental.Business.Services;

public class ReportService : IReportService
{
    private readonly IEquipmentDAO _equipmentDao;
    private readonly IRentalOrderDAO _orderDao;
    private readonly IRentalOrderDetailDAO _detailDao;
    private readonly IPaymentDAO _paymentDao;

    public ReportService(
        IEquipmentDAO equipmentDao,
        IRentalOrderDAO orderDao,
        IRentalOrderDetailDAO detailDao,
        IPaymentDAO paymentDao)
    {
        _equipmentDao = equipmentDao;
        _orderDao = orderDao;
        _detailDao = detailDao;
        _paymentDao = paymentDao;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
    {
        List<Equipment> allEquipments = await _equipmentDao.GetAllWithCategoryAsync();
        List<RentalOrder> activeOrders = await _orderDao.GetActiveOrdersAsync();
        DateTime today = DateTime.Today;
        DateTime monthStart = new(today.Year, today.Month, 1);
        List<RentalOrder> monthOrders = await _orderDao.GetByDateRangeAsync(monthStart, today);

        return new DashboardSummaryDto
        {
            AvailableEquipmentTypes = allEquipments.Count(e => e.Status == "Sẵn sàng" && e.AvailableQty > 0),
            TotalAvailableUnits = allEquipments.Where(e => e.Status == "Sẵn sàng").Sum(e => e.AvailableQty),
            ActiveOrderCount = activeOrders.Count,
            OverdueOrderCount = activeOrders.Count(o => o.Status == "Quá hạn" || o.ExpectedReturnDate.Date < today),
            MonthlyRevenue = monthOrders.Where(o => o.Status == "Đã trả").Sum(o => o.TotalAmount)
        };
    }

    public async Task<RevenueReportDto> GetRevenueReportAsync(DateTime fromDate, DateTime toDate)
    {
        DateTime start = fromDate.Date;
        DateTime end = toDate.Date < start ? start : toDate.Date;
        DateTime today = DateTime.Today;

        List<RentalOrder> ordersInRange = await _orderDao.GetByDateRangeAsync(start, end);
        List<RentalOrder> overdueOrders = await _orderDao.GetOverdueOrdersAsync(today);
        List<RentalOrderDetail> detailsInRange = await _detailDao.GetDetailsInDateRangeAsync(start, end);
        List<Payment> paymentsInRange = await _paymentDao.GetByDateRangeAsync(start, end);

        decimal totalRevenue = ordersInRange
            .Where(o => o.Status == "Đã trả")
            .Sum(o => o.TotalAmount);

        decimal depositCollected = paymentsInRange
            .Where(p => p.PaymentType == "Đặt cọc")
            .Sum(p => p.Amount);

        decimal depositRefunded = paymentsInRange
            .Where(p => p.PaymentType == "Hoàn cọc")
            .Sum(p => p.Amount);

        List<TopEquipmentDto> topEquipments = detailsInRange
            .GroupBy(d => new
            {
                d.EquipmentId,
                Code = d.Equipment?.Code ?? string.Empty,
                Name = d.Equipment?.Name ?? "Không xác định",
                Category = d.Equipment?.Category?.CategoryName ?? string.Empty
            })
            .Select(g =>
            {
                decimal estRev = g.Sum(d =>
                {
                    RentalOrder? o = d.RentalOrder;
                    DateTime endDt = o?.ActualReturnDate ?? o?.ExpectedReturnDate ?? today;
                    DateTime startDt = o?.RentDate ?? today;
                    int days = Math.Max(1, (endDt.Date - startDt.Date).Days);
                    return d.Quantity * d.UnitDailyRate * days + d.DamageFee;
                });

                return new TopEquipmentDto
                {
                    EquipmentId = g.Key.EquipmentId,
                    EquipmentCode = g.Key.Code,
                    EquipmentName = g.Key.Name,
                    CategoryName = g.Key.Category,
                    RentalCount = g.Select(x => x.RentalOrderId).Distinct().Count(),
                    TotalQuantityRented = g.Sum(x => x.Quantity),
                    EstimatedRevenue = estRev
                };
            })
            .OrderByDescending(x => x.TotalQuantityRented)
            .ThenByDescending(x => x.EstimatedRevenue)
            .Take(10)
            .ToList();

        List<OverdueOrderDto> overdueList = overdueOrders.Select(o => new OverdueOrderDto
        {
            RentalOrderId = o.RentalOrderId,
            OrderCode = o.OrderCode,
            CustomerName = o.Customer?.FullName ?? string.Empty,
            CustomerPhone = o.Customer?.Phone ?? string.Empty,
            RentDate = o.RentDate,
            ExpectedReturnDate = o.ExpectedReturnDate,
            DaysOverdue = Math.Max(1, (today - o.ExpectedReturnDate.Date).Days),
            TotalDeposit = o.TotalDeposit,
            EquipmentSummary = string.Join(", ", o.RentalOrderDetails.Select(d => $"{d.Equipment?.Name ?? "Thiết bị"} x{d.Quantity}"))
        }).ToList();

        List<PaymentViewDto> paymentList = paymentsInRange.Select(p => new PaymentViewDto
        {
            PaymentId = p.PaymentId,
            RentalOrderId = p.RentalOrderId,
            OrderCode = p.RentalOrder?.OrderCode ?? string.Empty,
            CustomerName = p.RentalOrder?.Customer?.FullName ?? string.Empty,
            PaymentDate = p.PaymentDate,
            Amount = p.Amount,
            PaymentType = p.PaymentType,
            PaymentMethod = p.PaymentMethod,
            Note = p.Note
        }).ToList();

        return new RevenueReportDto
        {
            FromDate = start,
            ToDate = end,
            TotalRevenue = totalRevenue,
            TotalDepositCollected = depositCollected,
            TotalDepositRefunded = depositRefunded,
            TotalOrdersInRange = ordersInRange.Count,
            ActiveOrderCount = ordersInRange.Count(o => o.Status != "Đã trả"),
            CompletedOrderCount = ordersInRange.Count(o => o.Status == "Đã trả"),
            OverdueOrderCount = overdueList.Count,
            TopEquipments = topEquipments,
            OverdueOrders = overdueList,
            Payments = paymentList
        };
    }
}
