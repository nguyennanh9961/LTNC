// [UI] [DI] [ASYNC] [EVENT] [CN6] Form Báo cáo doanh thu, cảnh báo đơn quá hạn, Top 10 thiết bị & lịch sử thanh toán
using EquipmentRental.Business.Interfaces;
using EquipmentRental.UI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace EquipmentRental.UI.Forms
{
    public partial class frmReport : Form
    {
        private readonly IReportService _reportService = null!; // Service tổng hợp báo cáo [DI]

        public frmReport() => InitializeComponent(); // Constructor rỗng cho WinForms Designer

        [ActivatorUtilitiesConstructor] // Constructor được DI Container gọi [DI]
        public frmReport(IReportService reportService)
        {
            _reportService = reportService;
            InitializeComponent();
            if (!AsyncUiHelper.IsInDesignMode(this))
            {
                UiTheme.InitGrids(dgvOverdueOrders, dgvTopEquipments, dgvPayments); // Cấu hình 3 lưới
                dtpFromDate.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); // Mặc định từ đầu tháng
                dtpToDate.Value = DateTime.Today; // Đến hôm nay
            }
        }

        private async void frmReport_Load(object? sender, EventArgs e) // [EVENT] [ASYNC] Tự nạp báo cáo tháng hiện tại
        {
            if (!AsyncUiHelper.IsInDesignMode(this) && _reportService != null)
                await AsyncUiHelper.RunAsync(this, LoadReportAsync, btnFilterReport);
        }

        private async Task LoadReportAsync() // Gọi ReportService và đổ số liệu vào 4 KPI + 3 tab lưới
        {
            if (dtpToDate.Value.Date < dtpFromDate.Value.Date) dtpToDate.Value = dtpFromDate.Value.Date; // Tự sửa nếu chọn ngày đến < ngày đi
            var r = await _reportService.GetRevenueReportAsync(dtpFromDate.Value, dtpToDate.Value);
            lblRepRevenueValue.Text = UiTheme.FormatVnd(r.TotalRevenue); // Doanh thu thực tế
            lblRepActiveValue.Text = r.ActiveOrderCount.ToString("N0"); // Đơn đang thuê
            lblRepOverdueValue.Text = r.OverdueOrderCount.ToString("N0"); // Đơn quá hạn
            lblRepDepositValue.Text = UiTheme.FormatVnd(r.TotalDepositCollected); // Tổng cọc đã thu
            dgvOverdueOrders.DataSource = r.OverdueOrders; // Tab 1: Cảnh báo quá hạn
            dgvTopEquipments.DataSource = r.TopEquipments; // Tab 2: Top 10 thiết bị
            dgvPayments.DataSource = r.Payments; // Tab 3: Lịch sử giao dịch
            lblOverdueBanner.Text = r.OverdueOrders.Count > 0 // Nội dung banner cảnh báo phía trên tab 1
                ? $"Cảnh báo: Hiện có {r.OverdueOrders.Count} phiếu thuê quá hạn cần liên hệ khách hàng thu hồi thiết bị!"
                : "Tuyệt vời: Không có phiếu thuê nào đang quá hạn.";
        }

        private Task LoadRangeAsync(DateTime? from = null, DateTime? to = null) // Helper dùng chung cho 3 nút lọc thời gian
        {
            if (from.HasValue) dtpFromDate.Value = from.Value;
            if (to.HasValue) dtpToDate.Value = to.Value;
            return AsyncUiHelper.RunAsync(this, LoadReportAsync, btnFilterReport, btnThisMonth, btnAllTime);
        }

        // --- [EVENT] 3 nút lọc thời gian ---
        private async void btnFilterReport_Click(object? sender, EventArgs e) => await LoadRangeAsync(); // Lọc theo khoảng ngày người dùng chọn
        private async void btnThisMonth_Click(object? sender, EventArgs e) => await LoadRangeAsync(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), DateTime.Today); // Nút nhanh "Tháng này"
        private async void btnAllTime_Click(object? sender, EventArgs e) => await LoadRangeAsync(new DateTime(2025, 1, 1), DateTime.Today.AddDays(1)); // Nút nhanh "Toàn thời gian"

        // --- [EVENT] Tô màu nổi bật số ngày trễ hạn & badge loại giao dịch ---
        private void dgvOverdueOrders_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvOverdueOrders.Columns[e.ColumnIndex].Name != "colDaysOverdue" || e.Value == null) return;
            e.CellStyle!.BackColor = UiTheme.DangerBg; // Nền đỏ cảnh báo
            e.CellStyle.ForeColor = UiTheme.DangerText; // Chữ đỏ đậm
            e.CellStyle.Font = UiTheme.BoldFont;
            e.Value = $"{e.Value} ngày"; // Nối đơn vị "ngày"
            e.FormattingApplied = true;
        }

        private void dgvPayments_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) => // Tô màu Đặt cọc / Thanh toán / Hoàn cọc
            UiTheme.FormatStatusColumn(dgvPayments, e, "colPayType");
    }
}
