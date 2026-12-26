// [UI] [DI] [ASYNC] [EVENT] [CN1] Form chính (App Shell Sidebar + Dashboard KPI + Tra cứu thiết bị debounce 300ms)
using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.UI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace EquipmentRental.UI.Forms
{
    public partial class frmMain : Form
    {
        private readonly IServiceProvider _sp = null!; // Dùng để tạo IServiceScope riêng cho mỗi Form con [DI]
        private readonly IEquipmentService _equipmentService = null!; // Service lọc thiết bị khả dụng
        private readonly ICategoryService _categoryService = null!; // Service nạp danh mục vào bộ lọc
        private readonly IReportService _reportService = null!; // Service nạp 4 thẻ KPI

        private IServiceScope? _childScope; // Scope DI hiện tại của Form con đang nhúng (dispose khi đổi tab)
        private Form? _childForm; // Tham chiếu Form con đang mở trong pnlChildHost
        private Button? _activeNav; // Nút menu Sidebar đang active (dùng cho nút Làm mới nhanh)
        private bool _suppressFilters; // Cờ chặn bắn sự kiện lọc hàng loạt khi đang nạp ComboBox / Reset

        public frmMain() => InitializeComponent(); // Constructor rỗng bắt buộc cho WinForms Designer

        [ActivatorUtilitiesConstructor] // Đánh dấu constructor mà DI Container sẽ gọi khi khởi tạo [DI]
        public frmMain(IServiceProvider sp, IEquipmentService equipmentService, ICategoryService categoryService, IReportService reportService)
        {
            (_sp, _equipmentService, _categoryService, _reportService) = (sp, equipmentService, categoryService, reportService);
            InitializeComponent();
            if (!AsyncUiHelper.IsInDesignMode(this)) // Chỉ gắn icon/grid khi chạy thật (không chạy trong Designer)
            {
                UiTheme.InitGrids(dgvAvailableEquipments); // Double-buffer + tắt AutoGenerateColumns
                // Gán 7 icon vector GDI+ cho Sidebar & nút Làm mới bằng vòng lặp gọn
                foreach (var (btn, kind, color, sz) in new (Button, UiIconKind, Color, int)[]
                {
                    (btnNavDashboard, UiIconKind.Dashboard, UiTheme.SidebarAccent, 20),
                    (btnNavEquipment, UiIconKind.Equipment, UiTheme.SidebarMuted, 20),
                    (btnNavCustomer, UiIconKind.Customers, UiTheme.SidebarMuted, 20),
                    (btnNavCreateRental, UiIconKind.CreateRental, UiTheme.SidebarMuted, 20),
                    (btnNavReturnRental, UiIconKind.ReturnRental, UiTheme.SidebarMuted, 20),
                    (btnNavReport, UiIconKind.Report, UiTheme.SidebarMuted, 20),
                    (btnQuickRefresh, UiIconKind.Refresh, Color.White, 16)
                }) btn.Image = UiIconFactory.CreateIcon(kind, color, sz);
                SetActiveNavButton(btnNavDashboard); // Mặc định tô sáng tab Dashboard
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e) // [EVENT] Dọn dẹp scope Form con khi thoát ứng dụng
        {
            DisposeCurrentChildScope();
            base.OnFormClosed(e);
        }

        private async void frmMain_Load(object? sender, EventArgs e) // [EVENT] [ASYNC] Tự nạp KPI & thiết bị khi mở app
        {
            if (AsyncUiHelper.IsInDesignMode(this) || _reportService == null) return;
            await LoadDashboardAsync();
        }

        // --- [ASYNC] Tải đồng bộ toàn bộ Dashboard (bọc trong AsyncUiHelper tránh xung đột DbContext) ---
        private Task LoadDashboardAsync() => AsyncUiHelper.RunAsync(this, async () =>
        {
            try
            {
                await LoadCategoryFilterAsync(); // Nạp dropdown danh mục
                await LoadKpisAsync(); // Nạp 4 thẻ số liệu KPI
                await LoadFilteredEquipmentsAsync(); // Nạp bảng thiết bị khả dụng
            }
            catch (Exception ex) // Thông báo thân thiện khi SQL Server/Docker chưa bật
            {
                UiTheme.Msg(this,
                    "Không thể kết nối Cơ sở dữ liệu SQL Server.\n" +
                    "1. Kiểm tra chuỗi kết nối 'EquipmentRentalDB' trong App.config\n" +
                    "2. Đã chạy EF Core Migration hoặc script Database\\EquipmentRental_Init.sql\n\n" +
                    $"Chi tiết kỹ thuật: {ex.InnerException?.Message ?? ex.Message}",
                    "Chưa kết nối được CSDL", MessageBoxIcon.Warning);
            }
        }, btnQuickRefresh, btnSearch);

        private async Task LoadCategoryFilterAsync() // Nạp danh sách danh mục vào cboFilterCategory
        {
            _suppressFilters = true; // Tắt tạm FilterControl_Changed khi đổi DataSource
            try
            {
                object? prev = cboFilterCategory.SelectedValue; // Nhớ lựa chọn cũ
                var list = await _categoryService.GetAllAsync(); // Lấy từ Business/DB
                list.Insert(0, new CategoryDto { CategoryId = 0, CategoryName = "-- Tất cả danh mục --" }); // Thêm dòng mặc định
                cboFilterCategory.DataSource = list;
                cboFilterCategory.DisplayMember = nameof(CategoryDto.CategoryName);
                cboFilterCategory.ValueMember = nameof(CategoryDto.CategoryId);
                if (prev != null) cboFilterCategory.SelectedValue = prev; // Khôi phục lựa chọn cũ nếu có
            }
            finally { _suppressFilters = false; } // Bật lại sự kiện lọc
        }

        private async Task LoadKpisAsync() // Cập nhật 4 thẻ KPI trên đầu Dashboard
        {
            var s = await _reportService.GetDashboardSummaryAsync();
            lblKpiAvailableValue.Text = s.AvailableEquipmentTypes.ToString("N0"); // Số loại thiết bị sẵn sàng
            lblKpiAvailableSub.Text = $"Tổng {s.TotalAvailableUnits:N0} đơn vị khả dụng"; // Tổng số cái
            lblKpiActiveValue.Text = s.ActiveOrderCount.ToString("N0"); // Số đơn đang thuê
            lblKpiOverdueValue.Text = s.OverdueOrderCount.ToString("N0"); // Số đơn quá hạn
            lblKpiRevenueValue.Text = UiTheme.FormatVnd(s.MonthlyRevenue); // Doanh thu tháng này
        }

        private async Task LoadFilteredEquipmentsAsync() // Truy vấn thiết bị theo từ khóa, danh mục, khoảng giá, checkbox
        {
            var items = await _equipmentService.GetAvailableEquipmentsAsync(new EquipmentFilterDto
            {
                Keyword = txtSearchKeyword.Text,
                CategoryId = cboFilterCategory.SelectedValue is int id && id > 0 ? id : null,
                MinDailyRate = nudMinRate.Value > 0 ? nudMinRate.Value : null,
                MaxDailyRate = nudMaxRate.Value > 0 ? nudMaxRate.Value : null,
                OnlyAvailable = chkOnlyAvailable.Checked
            });
            dgvAvailableEquipments.DataSource = items; // Đổ kết quả lên lưới
            lblGridHeader.Text = $"Danh sách Thiết bị khả dụng ({items.Count} kết quả)"; // Cập nhật tiêu đề đếm số dòng
        }

        // --- [DI] Tạo IServiceScope riêng cho mỗi Form con và nhúng vào pnlChildHost ---
        private void OpenChildForm<TForm>(Button nav, string title, string subtitle) where TForm : Form
        {
            DisposeCurrentChildScope(); // Đóng Form cũ & giải phóng DbContext cũ trước
            _childScope = _sp.CreateScope(); // Tạo Scope DI mới (một DbContext mới hoàn toàn)
            var child = _childScope.ServiceProvider.GetRequiredService<TForm>(); // Resolve Form qua DI
            _childForm = child;
            child.TopLevel = false; // Cho phép nhúng Form bên trong Panel
            child.FormBorderStyle = FormBorderStyle.None; // Ẩn viền cửa sổ con
            child.Dock = DockStyle.Fill; // Lấp đầy vùng nội dung

            pnlDashboard.Visible = false; // Ẩn trang Dashboard
            pnlChildHost.Controls.Clear();
            pnlChildHost.Controls.Add(child);
            pnlChildHost.Visible = true;
            child.Show(); // Kích hoạt sự kiện Load của Form con

            lblPageTitle.Text = title; // Cập nhật tiêu đề header
            lblPageSubtitle.Text = subtitle;
            SetActiveNavButton(nav); // Tô sáng menu đang chọn
        }

        private void DisposeCurrentChildScope() // Đóng Form con và hủy Scope DI (tránh rò rỉ connection/memory)
        {
            if (_childForm is { IsDisposed: false }) { _childForm.Close(); _childForm.Dispose(); }
            _childForm = null;
            _childScope?.Dispose();
            _childScope = null;
        }

        private void SetActiveNavButton(Button target) // Đổi màu nền/chữ nút active & di chuyển thanh chỉ báo xanh
        {
            foreach (Button btn in new[] { btnNavDashboard, btnNavEquipment, btnNavCustomer, btnNavCreateRental, btnNavReturnRental, btnNavReport })
            {
                bool active = ReferenceEquals(btn, target);
                btn.BackColor = active ? UiTheme.SidebarActive : UiTheme.SidebarBg;
                btn.ForeColor = active ? Color.White : Color.FromArgb(203, 213, 225);
            }
            _activeNav = target;
            pnlNavIndicator.Top = target.Top; // Kéo thanh indicator ngang với nút đang chọn
            pnlNavIndicator.BringToFront();
        }

        // --- [EVENT] 6 nút điều hướng Sidebar ---
        private async void btnNavDashboard_Click(object? sender, EventArgs e) // Quay về Dashboard CN1 và làm mới KPI
        {
            DisposeCurrentChildScope();
            pnlChildHost.Visible = false;
            pnlDashboard.Visible = true;
            lblPageTitle.Text = "Tổng quan && Tra cứu thiết bị khả dụng";
            lblPageSubtitle.Text = "Tra cứu nhanh thiết bị khả dụng theo danh mục, khoảng giá thuê và tồn kho";
            SetActiveNavButton(btnNavDashboard);
            await LoadDashboardAsync();
        }

        private void btnNavEquipment_Click(object? sender, EventArgs e) => // Mở CN2: Quản lý Thiết bị & Danh mục
            OpenChildForm<frmEquipment>(btnNavEquipment, "Quản lý Danh mục && Thiết bị cho thuê", "Thêm, sửa, xóa danh mục và cập nhật giá thuê ngày, tiền cọc, tồn kho thiết bị");

        private void btnNavCustomer_Click(object? sender, EventArgs e) => // Mở CN3: Quản lý Khách hàng & Lịch sử thuê
            OpenChildForm<frmCustomer>(btnNavCustomer, "Quản lý Khách hàng && Lịch sử thuê", "Tra cứu thông tin khách hàng, kiểm tra trùng SĐT/CCCD và lịch sử thuê đa bảng");

        private void btnNavCreateRental_Click(object? sender, EventArgs e) => // Mở CN4: Lập Phiếu thuê & Thu cọc
            OpenChildForm<frmCreateRental>(btnNavCreateRental, "Lập Phiếu thuê thiết bị", "Chọn khách hàng, thiết bị khả dụng và ghi nhận tiền cọc (Transaction đa bảng)");

        private void btnNavReturnRental_Click(object? sender, EventArgs e) => // Mở CN5: Trả thiết bị & Tất toán
            OpenChildForm<frmReturnRental>(btnNavReturnRental, "Trả thiết bị && Thanh toán / Hoàn cọc", "Tính tiền thuê thực tế, phụ phí quá hạn, phí hư hỏng và tất toán giao dịch");

        private void btnNavReport_Click(object? sender, EventArgs e) => // Mở CN6: Thống kê Doanh thu & Đơn quá hạn
            OpenChildForm<frmReport>(btnNavReport, "Thống kê Doanh thu && Cảnh báo đơn quá hạn", "Theo dõi doanh thu, top thiết bị thuê nhiều nhất và cảnh báo phiếu quá hạn trả");

        private async void btnQuickRefresh_Click(object? sender, EventArgs e) // [EVENT] Tải lại đúng màn hình đang mở
        {
            if (ReferenceEquals(_activeNav, btnNavDashboard)) await LoadDashboardAsync();
            else if (ReferenceEquals(_activeNav, btnNavEquipment)) btnNavEquipment_Click(sender, e);
            else if (ReferenceEquals(_activeNav, btnNavCustomer)) btnNavCustomer_Click(sender, e);
            else if (ReferenceEquals(_activeNav, btnNavCreateRental)) btnNavCreateRental_Click(sender, e);
            else if (ReferenceEquals(_activeNav, btnNavReturnRental)) btnNavReturnRental_Click(sender, e);
            else if (ReferenceEquals(_activeNav, btnNavReport)) btnNavReport_Click(sender, e);
        }

        // --- [EVENT] Bộ lọc tra cứu Dashboard (Debounce 300ms bằng Timer) ---
        private async void btnSearch_Click(object? sender, EventArgs e) => // Bấm nút Tìm kiếm
            await AsyncUiHelper.RunAsync(this, LoadFilteredEquipmentsAsync, btnSearch, btnResetFilter);

        private async void btnResetFilter_Click(object? sender, EventArgs e) // Xóa sạch điều kiện lọc và tìm lại
        {
            _suppressFilters = true;
            try
            {
                txtSearchKeyword.Clear();
                if (cboFilterCategory.Items.Count > 0) cboFilterCategory.SelectedIndex = 0;
                nudMinRate.Value = nudMaxRate.Value = 0;
                chkOnlyAvailable.Checked = true;
            }
            finally { _suppressFilters = false; }
            await AsyncUiHelper.RunAsync(this, LoadFilteredEquipmentsAsync, btnSearch, btnResetFilter);
        }

        private void txtSearchKeyword_TextChanged(object? sender, EventArgs e) // Mỗi lần gõ reset bộ đếm Timer 300ms (debounce)
        {
            if (_suppressFilters) return;
            tmrSearchDebounce.Stop();
            tmrSearchDebounce.Start(); // Chờ người dùng ngừng gõ 300ms mới gọi DB
        }

        private async void tmrSearchDebounce_Tick(object? sender, EventArgs e) // Hết 300ms thì dừng Timer và chạy truy vấn
        {
            tmrSearchDebounce.Stop();
            await AsyncUiHelper.RunAsync(this, LoadFilteredEquipmentsAsync);
        }

        private async void FilterControl_Changed(object? sender, EventArgs e) // Đổi danh mục / giá / checkbox -> lọc ngay
        {
            if (!_suppressFilters) await AsyncUiHelper.RunAsync(this, LoadFilteredEquipmentsAsync);
        }

        private void dgvAvailableEquipments_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) => // Tô màu badge trạng thái
            UiTheme.FormatStatusColumn(dgvAvailableEquipments, e, "colStatus");
    }
}
