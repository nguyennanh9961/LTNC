namespace EquipmentRental.Business.DTOs;

public class RentalOrderSummaryDto
{
    public int RentalOrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public DateTime RentDate { get; set; }
    public DateTime ExpectedReturnDate { get; set; }
    public DateTime? ActualReturnDate { get; set; }
    public decimal TotalDeposit { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public int EquipmentLineCount { get; set; }
    public string EquipmentSummary { get; set; } = string.Empty;
}

public class RentalOrderDetailViewDto
{
    public int DetailId { get; set; }
    public int RentalOrderId { get; set; }
    public int EquipmentId { get; set; }
    public string EquipmentCode { get; set; } = string.Empty;
    public string EquipmentName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitDailyRate { get; set; }
    public decimal UnitDeposit { get; set; }
    public decimal DamageFee { get; set; }
    public string? Note { get; set; }
}

public class PaymentViewDto
{
    public int PaymentId { get; set; }
    public int RentalOrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public string PaymentType { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public string? Note { get; set; }
}
