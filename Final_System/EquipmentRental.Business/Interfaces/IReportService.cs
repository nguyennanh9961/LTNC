// [BUSINESS] [ASYNC] [CN1] [CN6] Hợp đồng nghiệp vụ Dashboard KPI & Báo cáo thống kê
using EquipmentRental.Business.DTOs;

namespace EquipmentRental.Business.Interfaces;

public interface IReportService
{
    Task<DashboardSummaryDto> GetDashboardSummaryAsync(); // Lấy số liệu 4 thẻ KPI trên frmMain
    Task<RevenueReportDto> GetRevenueReportAsync(DateTime fromDate, DateTime toDate); // Tổng hợp doanh thu, quá hạn, Top 10, thanh toán
}
