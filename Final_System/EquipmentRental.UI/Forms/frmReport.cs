using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.UI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace EquipmentRental.UI.Forms
{
    public partial class frmReport : Form
    {
        private readonly IReportService _reportService = null!;

        public frmReport()
        {
            InitializeComponent();
        }

        [ActivatorUtilitiesConstructor]
        public frmReport(IReportService reportService)
        {
            _reportService = reportService;
            InitializeComponent();

            if (!AsyncUiHelper.IsInDesignMode(this))
            {
                UiTheme.EnableDoubleBuffering(dgvOverdueOrders);
                UiTheme.EnableDoubleBuffering(dgvTopEquipments);
                UiTheme.EnableDoubleBuffering(dgvPayments);
                dgvOverdueOrders.AutoGenerateColumns = false;
                dgvTopEquipments.AutoGenerateColumns = false;
                dgvPayments.AutoGenerateColumns = false;
                dtpFromDate.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                dtpToDate.Value = DateTime.Today;
            }
        }

        private async void frmReport_Load(object? sender, EventArgs e)
        {
            if (AsyncUiHelper.IsInDesignMode(this) || _reportService == null) return;
            await AsyncUiHelper.RunAsync(this, LoadReportAsync, btnFilterReport);
        }

        private async Task LoadReportAsync()
        {
            if (dtpToDate.Value.Date < dtpFromDate.Value.Date)
            {
                dtpToDate.Value = dtpFromDate.Value.Date;
            }

            RevenueReportDto report = await _reportService.GetRevenueReportAsync(dtpFromDate.Value, dtpToDate.Value);

            lblRepRevenueValue.Text = UiTheme.FormatVnd(report.TotalRevenue);
            lblRepActiveValue.Text = report.ActiveOrderCount.ToString("N0");
            lblRepOverdueValue.Text = report.OverdueOrderCount.ToString("N0");
            lblRepDepositValue.Text = UiTheme.FormatVnd(report.TotalDepositCollected);

            dgvOverdueOrders.DataSource = report.OverdueOrders;
            dgvTopEquipments.DataSource = report.TopEquipments;
            dgvPayments.DataSource = report.Payments;

            lblOverdueBanner.Text = report.OverdueOrders.Count > 0
                ? $"Cảnh báo: Hiện có {report.OverdueOrders.Count} phiếu thuê quá hạn cần liên hệ khách hàng thu hồi thiết bị!"
                : "Tuyệt vời: Không có phiếu thuê nào đang quá hạn.";
        }

        private async void btnFilterReport_Click(object? sender, EventArgs e)
        {
            await AsyncUiHelper.RunAsync(this, LoadReportAsync, btnFilterReport, btnThisMonth, btnAllTime);
        }

        private async void btnThisMonth_Click(object? sender, EventArgs e)
        {
            dtpFromDate.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpToDate.Value = DateTime.Today;
            await AsyncUiHelper.RunAsync(this, LoadReportAsync, btnFilterReport, btnThisMonth, btnAllTime);
        }

        private async void btnAllTime_Click(object? sender, EventArgs e)
        {
            dtpFromDate.Value = new DateTime(2025, 1, 1);
            dtpToDate.Value = DateTime.Today.AddDays(1);
            await AsyncUiHelper.RunAsync(this, LoadReportAsync, btnFilterReport, btnThisMonth, btnAllTime);
        }

        private void dgvOverdueOrders_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvOverdueOrders.Columns[e.ColumnIndex].Name == "colDaysOverdue" && e.Value != null)
            {
                e.CellStyle!.BackColor = UiTheme.DangerBg;
                e.CellStyle.ForeColor = UiTheme.DangerText;
                e.CellStyle.Font = UiTheme.BoldFont;
                e.Value = $"{e.Value} ngày";
                e.FormattingApplied = true;
            }
        }

        private void dgvPayments_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvPayments.Columns[e.ColumnIndex].Name == "colPayType" && e.Value != null)
            {
                UiTheme.ApplyStatusBadgeStyle(e.CellStyle!, e.Value.ToString());
            }
        }
    }
}
