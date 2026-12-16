namespace EquipmentRental.Business.DTOs;

public class ReturnRequestDto
{
    public int RentalOrderId { get; set; }
    public DateTime ActualReturnDate { get; set; } = DateTime.Now;
    public string PaymentMethod { get; set; } = "Tiền mặt";
    public string? Note { get; set; }
    public List<ReturnDetailDamageDto> DetailDamages { get; set; } = new();
}

public class ReturnDetailDamageDto
{
    public int DetailId { get; set; }
    public decimal DamageFee { get; set; }
    public string? Note { get; set; }
}

public class ReturnCalculationDto
{
    public int RentalDays { get; set; }
    public int OverdueDays { get; set; }
    public decimal BaseRentalFee { get; set; }
    public decimal OverdueFee { get; set; }
    public decimal TotalDamageFee { get; set; }
    public decimal GrandTotal { get; set; }
    public decimal TotalDeposit { get; set; }
    /// <summary>
    /// Dương (> 0): Khách cần trả thêm; Âm (< 0): Cửa hàng hoàn cọc lại cho khách.
    /// </summary>
    public decimal NetAmount { get; set; }
    public string SettlementType => NetAmount < 0 ? "Hoàn cọc" : "Thanh toán";
    public decimal SettlementAmount => Math.Abs(NetAmount);
}
