// [BUSINESS] [CN1] [CN6] DTO tổng hợp cho KPI Dashboard và Báo cáo doanh thu / cảnh báo quá hạn
namespace EquipmentRental.Business.DTOs;

public class RevenueReportDto // Gói dữ liệu báo cáo đầy đủ trả cho frmReport
{
    public DateTime FromDate { get; set; } // Ngày bắt đầu kỳ báo cáo
    public DateTime ToDate { get; set; } // Ngày kết thúc kỳ báo cáo
    public decimal TotalRevenue { get; set; } // Tổng doanh thu (chỉ tính đơn "Đã trả")
    public decimal TotalDepositCollected { get; set; } // Tổng tiền cọc đã thu trong kỳ
    public decimal TotalDepositRefunded { get; set; } // Tổng tiền cọc đã hoàn trong kỳ
    public int TotalOrdersInRange { get; set; } // Tổng số phiếu phát sinh trong kỳ
    public int ActiveOrderCount { get; set; } // Số phiếu chưa trả trong kỳ
    public int CompletedOrderCount { get; set; } // Số phiếu đã hoàn tất trả trong kỳ
    public int OverdueOrderCount { get; set; } // Số phiếu hiện đang quá hạn
    public List<TopEquipmentDto> TopEquipments { get; set; } = []; // Danh sách Top 10 thiết bị thuê nhiều nhất
    public List<OverdueOrderDto> OverdueOrders { get; set; } = []; // Danh sách đơn quá hạn cần thu hồi
    public List<PaymentViewDto> Payments { get; set; } = []; // Lịch sử giao dịch thu/hoàn trong kỳ
}

public class TopEquipmentDto // Một dòng thống kê thiết bị thuê nhiều nhất
{
    public int EquipmentId { get; set; } // ID thiết bị
    public string EquipmentCode { get; set; } = ""; // Mã thiết bị
    public string EquipmentName { get; set; } = ""; // Tên thiết bị
    public string CategoryName { get; set; } = ""; // Tên danh mục
    public int RentalCount { get; set; } // Số phiếu thuê khác nhau có chứa thiết bị này
    public int TotalQuantityRented { get; set; } // Tổng số lượt/cái đã cho thuê
    public decimal EstimatedRevenue { get; set; } // Doanh thu ước tính của thiết bị (gồm DamageFee)
}

public class OverdueOrderDto // Một dòng cảnh báo đơn quá hạn
{
    public int RentalOrderId { get; set; } // ID phiếu thuê
    public string OrderCode { get; set; } = ""; // Mã phiếu thuê
    public string CustomerName { get; set; } = ""; // Tên khách cần liên hệ
    public string CustomerPhone { get; set; } = ""; // SĐT khách cần gọi
    public DateTime RentDate { get; set; } // Ngày thuê
    public DateTime ExpectedReturnDate { get; set; } // Ngày hẹn trả đã qua
    public int DaysOverdue { get; set; } // Số ngày trễ hạn (>= 1)
    public decimal TotalDeposit { get; set; } // Tiền cọc đang giữ
    public string EquipmentSummary { get; set; } = ""; // Danh sách thiết bị chưa trả
}

public class DashboardSummaryDto // Số liệu 4 thẻ KPI trên trang chủ frmMain (CN1)
{
    public int AvailableEquipmentTypes { get; set; } // Số loại thiết bị đang sẵn sàng (AvailableQty > 0)
    public int TotalAvailableUnits { get; set; } // Tổng số chiếc/bộ thiết bị khả dụng
    public int ActiveOrderCount { get; set; } // Tổng số phiếu đang thuê / chưa trả
    public int OverdueOrderCount { get; set; } // Tổng số phiếu quá hạn
    public decimal MonthlyRevenue { get; set; } // Doanh thu tháng hiện tại (đơn đã trả)
}
