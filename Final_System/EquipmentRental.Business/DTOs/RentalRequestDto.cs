namespace EquipmentRental.Business.DTOs;

public class RentalRequestDto
{
    public string OrderCode { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public DateTime RentDate { get; set; } = DateTime.Now;
    public DateTime ExpectedReturnDate { get; set; } = DateTime.Now.AddDays(1);
    public string PaymentMethod { get; set; } = "Tiền mặt";
    public string? PaymentNote { get; set; }
    public List<RentalRequestItemDto> Items { get; set; } = new();
}

public class RentalRequestItemDto
{
    public int EquipmentId { get; set; }
    public int Quantity { get; set; }
    public string? Note { get; set; }
}
