namespace EquipmentRental.Business.DTOs;

public class CustomerDto
{
    public int CustomerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string IdentityCard { get; set; } = string.Empty;
    public string? Address { get; set; }
    public DateTime CreatedAt { get; set; }
    public int TotalOrders { get; set; }
    public int ActiveOrders { get; set; }
}

public class CustomerRentalHistoryDto
{
    public int RentalOrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public DateTime RentDate { get; set; }
    public DateTime ExpectedReturnDate { get; set; }
    public DateTime? ActualReturnDate { get; set; }
    public string EquipmentSummary { get; set; } = string.Empty;
    public int TotalItems { get; set; }
    public decimal TotalDeposit { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
}
