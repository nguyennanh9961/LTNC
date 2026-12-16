namespace EquipmentRental.Business.DTOs;

public class EquipmentDto
{
    public int EquipmentId { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal DailyRate { get; set; }
    public decimal DepositAmount { get; set; }
    public int TotalQty { get; set; }
    public int AvailableQty { get; set; }
    public string Status { get; set; } = "Sẵn sàng";
}

public class EquipmentFilterDto
{
    public string? Keyword { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MinDailyRate { get; set; }
    public decimal? MaxDailyRate { get; set; }
    public bool OnlyAvailable { get; set; } = true;
}
