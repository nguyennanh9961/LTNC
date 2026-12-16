namespace EquipmentRental.Business.DTOs;

public class RevenueReportDto
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TotalDepositCollected { get; set; }
    public decimal TotalDepositRefunded { get; set; }
    public int TotalOrdersInRange { get; set; }
    public int ActiveOrderCount { get; set; }
    public int CompletedOrderCount { get; set; }
    public int OverdueOrderCount { get; set; }
    public List<TopEquipmentDto> TopEquipments { get; set; } = new();
    public List<OverdueOrderDto> OverdueOrders { get; set; } = new();
    public List<PaymentViewDto> Payments { get; set; } = new();
}

public class TopEquipmentDto
{
    public int EquipmentId { get; set; }
    public string EquipmentCode { get; set; } = string.Empty;
    public string EquipmentName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int RentalCount { get; set; }
    public int TotalQuantityRented { get; set; }
    public decimal EstimatedRevenue { get; set; }
}

public class OverdueOrderDto
{
    public int RentalOrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public DateTime RentDate { get; set; }
    public DateTime ExpectedReturnDate { get; set; }
    public int DaysOverdue { get; set; }
    public decimal TotalDeposit { get; set; }
    public string EquipmentSummary { get; set; } = string.Empty;
}

public class DashboardSummaryDto
{
    public int AvailableEquipmentTypes { get; set; }
    public int TotalAvailableUnits { get; set; }
    public int ActiveOrderCount { get; set; }
    public int OverdueOrderCount { get; set; }
    public decimal MonthlyRevenue { get; set; }
}
