using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.UI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace EquipmentRental.UI.Forms
{
    public partial class frmMain : Form
    {
        private readonly IServiceProvider _serviceProvider = null!;
        private readonly IEquipmentService _equipmentService = null!;
        private readonly ICategoryService _categoryService = null!;
        private readonly IReportService _reportService = null!;

        private IServiceScope? _activeChildScope;
        private Form? _activeChildForm;
        private Button? _activeNavButton;
        private bool _isSuppressingFilterEvents;

        public frmMain()
        {
            InitializeComponent();
        }

        [ActivatorUtilitiesConstructor]
        public frmMain(
            IServiceProvider serviceProvider,
            IEquipmentService equipmentService,
            ICategoryService categoryService,
            IReportService reportService)
        {
            _serviceProvider = serviceProvider;
            _equipmentService = equipmentService;
            _categoryService = categoryService;
            _reportService = reportService;

            InitializeComponent();

            if (!AsyncUiHelper.IsInDesignMode(this))
            {
                InitializeRuntimeEnhancements();
            }
        }

        private void InitializeRuntimeEnhancements()
        {
            UiTheme.EnableDoubleBuffering(dgvAvailableEquipments);
            dgvAvailableEquipments.AutoGenerateColumns = false;

            btnNavDashboard.Image = UiIconFactory.CreateIcon(UiIconKind.Dashboard, UiTheme.SidebarAccent);
            btnNavEquipment.Image = UiIconFactory.CreateIcon(UiIconKind.Equipment, UiTheme.SidebarMuted);
            btnNavCustomer.Image = UiIconFactory.CreateIcon(UiIconKind.Customers, UiTheme.SidebarMuted);
            btnNavCreateRental.Image = UiIconFactory.CreateIcon(UiIconKind.CreateRental, UiTheme.SidebarMuted);
            btnNavReturnRental.Image = UiIconFactory.CreateIcon(UiIconKind.ReturnRental, UiTheme.SidebarMuted);
            btnNavReport.Image = UiIconFactory.CreateIcon(UiIconKind.Report, UiTheme.SidebarMuted);
            btnQuickRefresh.Image = UiIconFactory.CreateIcon(UiIconKind.Refresh, Color.White, 16);

            SetActiveNavButton(btnNavDashboard);
        }

        private async void frmMain_Load(object? sender, EventArgs e)
        {
            if (AsyncUiHelper.IsInDesignMode(this) || _reportService == null)
            {
                return;
            }

            await LoadDashboardAsync();
        }

        private async Task LoadDashboardAsync()
        {
            try
            {
                btnQuickRefresh.Enabled = false;
                btnSearch.Enabled = false;
                Cursor = Cursors.WaitCursor;

                await LoadCategoryFilterAsync();
                await LoadKpisAsync();
                await LoadFilteredEquipmentsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Không thể kết nối Cơ sở dữ liệu SQL Server.\n" +
                    "Vui lòng kiểm tra:\n" +
                    "1. Chuỗi kết nối 'EquipmentRentalDB' trong App.config\n" +
                    "2. Đã chạy EF Core Migration (Update-Database) hoặc script Database\\EquipmentRental_Init.sql\n\n" +
                    $"Chi tiết kỹ thuật: {ex.InnerException?.Message ?? ex.Message}",
                    "Chưa kết nối được CSDL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnQuickRefresh.Enabled = true;
                btnSearch.Enabled = true;
            }
        }

        private async Task LoadCategoryFilterAsync()
        {
            _isSuppressingFilterEvents = true;
            try
            {
                object? previousVal = cboFilterCategory.SelectedValue;
                List<CategoryDto> categories = await _categoryService.GetAllAsync();
                categories.Insert(0, new CategoryDto { CategoryId = 0, CategoryName = "-- Tất cả danh mục --" });

                cboFilterCategory.DataSource = categories;
                cboFilterCategory.DisplayMember = nameof(CategoryDto.CategoryName);
                cboFilterCategory.ValueMember = nameof(CategoryDto.CategoryId);

                if (previousVal != null)
                {
                    cboFilterCategory.SelectedValue = previousVal;
                }
            }
            finally
            {
                _isSuppressingFilterEvents = false;
            }
        }

        private async Task LoadKpisAsync()
        {
            DashboardSummaryDto summary = await _reportService.GetDashboardSummaryAsync();
            lblKpiAvailableValue.Text = summary.AvailableEquipmentTypes.ToString("N0");
            lblKpiAvailableSub.Text = $"Tổng {summary.TotalAvailableUnits:N0} đơn vị khả dụng";
            lblKpiActiveValue.Text = summary.ActiveOrderCount.ToString("N0");
            lblKpiOverdueValue.Text = summary.OverdueOrderCount.ToString("N0");
            lblKpiRevenueValue.Text = UiTheme.FormatVnd(summary.MonthlyRevenue);
        }

        private async Task LoadFilteredEquipmentsAsync()
        {
            int? categoryId = cboFilterCategory.SelectedValue is int id && id > 0 ? id : null;
            decimal? minRate = nudMinRate.Value > 0 ? nudMinRate.Value : null;
            decimal? maxRate = nudMaxRate.Value > 0 ? nudMaxRate.Value : null;

            var filter = new EquipmentFilterDto
            {
                Keyword = txtSearchKeyword.Text,
                CategoryId = categoryId,
                MinDailyRate = minRate,
                MaxDailyRate = maxRate,
                OnlyAvailable = chkOnlyAvailable.Checked
            };

            List<EquipmentDto> items = await _equipmentService.GetAvailableEquipmentsAsync(filter);
            dgvAvailableEquipments.DataSource = items;
            lblGridHeader.Text = $"Danh sách Thiết bị khả dụng ({items.Count} kết quả)";
        }

        private void ShowDashboardView()
        {
            DisposeCurrentChildScope();
            pnlChildHost.Visible = false;
            pnlDashboard.Visible = true;
            lblPageTitle.Text = "Tổng quan & Tra cứu thiết bị khả dụng";
            lblPageSubtitle.Text = "Tra cứu nhanh thiết bị khả dụng theo danh mục, khoảng giá thuê và tồn kho";
            SetActiveNavButton(btnNavDashboard);
        }

        private void OpenChildForm<TForm>(Button navButton, string title, string subtitle) where TForm : Form
        {
            DisposeCurrentChildScope();

            _activeChildScope = _serviceProvider.CreateScope();
            var child = _activeChildScope.ServiceProvider.GetRequiredService<TForm>();
            _activeChildForm = child;

            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;

            pnlDashboard.Visible = false;
            pnlChildHost.Controls.Clear();
            pnlChildHost.Controls.Add(child);
            pnlChildHost.Visible = true;
            child.Show();

            lblPageTitle.Text = title;
            lblPageSubtitle.Text = subtitle;
            SetActiveNavButton(navButton);
        }

        private void DisposeCurrentChildScope()
        {
            if (_activeChildForm != null)
            {
                if (!_activeChildForm.IsDisposed)
                {
                    _activeChildForm.Close();
                    _activeChildForm.Dispose();
                }
                _activeChildForm = null;
            }

            _activeChildScope?.Dispose();
            _activeChildScope = null;
        }

        private void SetActiveNavButton(Button target)
        {
            Button[] allNavs =
            [
                btnNavDashboard,
                btnNavEquipment,
                btnNavCustomer,
                btnNavCreateRental,
                btnNavReturnRental,
                btnNavReport
            ];

            foreach (Button btn in allNavs)
            {
                bool active = ReferenceEquals(btn, target);
                btn.BackColor = active ? UiTheme.SidebarActive : UiTheme.SidebarBg;
                btn.ForeColor = active ? Color.White : Color.FromArgb(203, 213, 225);
            }

            _activeNavButton = target;
            pnlNavIndicator.Top = target.Top;
            pnlNavIndicator.BringToFront();
        }

        private async void btnNavDashboard_Click(object? sender, EventArgs e)
        {
            ShowDashboardView();
            await LoadDashboardAsync();
        }

        private void btnNavEquipment_Click(object? sender, EventArgs e)
        {
            OpenChildForm<frmEquipment>(
                btnNavEquipment,
                "Quản lý Danh mục & Thiết bị cho thuê",
                "Thêm, sửa, xóa danh mục và cập nhật giá thuê ngày, tiền cọc, tồn kho thiết bị");
        }

        private void btnNavCustomer_Click(object? sender, EventArgs e)
        {
            OpenChildForm<frmCustomer>(
                btnNavCustomer,
                "Quản lý Khách hàng & Lịch sử thuê",
                "Tra cứu thông tin khách hàng, kiểm tra trùng SĐT/CCCD và lịch sử thuê đa bảng");
        }

        private void btnNavCreateRental_Click(object? sender, EventArgs e)
        {
            OpenChildForm<frmCreateRental>(
                btnNavCreateRental,
                "Lập Phiếu thuê thiết bị",
                "Chọn khách hàng, thiết bị khả dụng và ghi nhận tiền cọc (Transaction đa bảng)");
        }

        private void btnNavReturnRental_Click(object? sender, EventArgs e)
        {
            OpenChildForm<frmReturnRental>(
                btnNavReturnRental,
                "Trả thiết bị & Thanh toán / Hoàn cọc",
                "Tính tiền thuê thực tế, phụ phí quá hạn, phí hư hỏng và tất toán giao dịch");
        }

        private void btnNavReport_Click(object? sender, EventArgs e)
        {
            OpenChildForm<frmReport>(
                btnNavReport,
                "Thống kê Doanh thu & Cảnh báo đơn quá hạn",
                "Theo dõi doanh thu, top thiết bị thuê nhiều nhất và cảnh báo phiếu quá hạn trả");
        }

        private async void btnQuickRefresh_Click(object? sender, EventArgs e)
        {
            if (ReferenceEquals(_activeNavButton, btnNavDashboard))
            {
                await LoadDashboardAsync();
                return;
            }

            if (ReferenceEquals(_activeNavButton, btnNavEquipment)) btnNavEquipment_Click(sender, e);
            else if (ReferenceEquals(_activeNavButton, btnNavCustomer)) btnNavCustomer_Click(sender, e);
            else if (ReferenceEquals(_activeNavButton, btnNavCreateRental)) btnNavCreateRental_Click(sender, e);
            else if (ReferenceEquals(_activeNavButton, btnNavReturnRental)) btnNavReturnRental_Click(sender, e);
            else if (ReferenceEquals(_activeNavButton, btnNavReport)) btnNavReport_Click(sender, e);
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            await AsyncUiHelper.RunAsync(this, LoadFilteredEquipmentsAsync, btnSearch, btnResetFilter);
        }

        private async void btnResetFilter_Click(object? sender, EventArgs e)
        {
            _isSuppressingFilterEvents = true;
            try
            {
                txtSearchKeyword.Clear();
                if (cboFilterCategory.Items.Count > 0) cboFilterCategory.SelectedIndex = 0;
                nudMinRate.Value = 0;
                nudMaxRate.Value = 0;
                chkOnlyAvailable.Checked = true;
            }
            finally
            {
                _isSuppressingFilterEvents = false;
            }

            await AsyncUiHelper.RunAsync(this, LoadFilteredEquipmentsAsync, btnSearch, btnResetFilter);
        }

        private void txtSearchKeyword_TextChanged(object? sender, EventArgs e)
        {
            if (_isSuppressingFilterEvents) return;
            tmrSearchDebounce.Stop();
            tmrSearchDebounce.Start();
        }

        private async void tmrSearchDebounce_Tick(object? sender, EventArgs e)
        {
            tmrSearchDebounce.Stop();
            await AsyncUiHelper.RunAsync(this, LoadFilteredEquipmentsAsync);
        }

        private async void FilterControl_Changed(object? sender, EventArgs e)
        {
            if (_isSuppressingFilterEvents) return;
            await AsyncUiHelper.RunAsync(this, LoadFilteredEquipmentsAsync);
        }

        private void dgvAvailableEquipments_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvAvailableEquipments.Columns[e.ColumnIndex].Name == "colStatus" && e.Value != null)
            {
                UiTheme.ApplyStatusBadgeStyle(e.CellStyle!, e.Value.ToString());
            }
        }
    }
}
