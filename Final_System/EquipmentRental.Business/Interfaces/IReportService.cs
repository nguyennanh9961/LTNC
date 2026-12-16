using EquipmentRental.Business.DTOs;

namespace EquipmentRental.Business.Interfaces;

public interface IReportService
{
    Task<DashboardSummaryDto> GetDashboardSummaryAsync();
    Task<RevenueReportDto> GetRevenueReportAsync(DateTime fromDate, DateTime toDate);
}
