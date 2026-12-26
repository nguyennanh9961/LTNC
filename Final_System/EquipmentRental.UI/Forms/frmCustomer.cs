// [UI] [DI] [ASYNC] [EVENT] [CN3] Form quản lý Khách hàng & xem Lịch sử thuê đa bảng (4 thực thể)
using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.UI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace EquipmentRental.UI.Forms
{
    public partial class frmCustomer : Form
    {
        private readonly ICustomerService _customerService = null!; // Service nghiệp vụ khách hàng [DI]
        private int? _selectedId; // ID khách hàng đang chọn (null = chế độ thêm mới)
        private bool _isLoading; // Cờ chặn SelectionChanged chạy chồng khi đang bind DataSource

        public frmCustomer() => InitializeComponent(); // Constructor rỗng cho WinForms Designer

        [ActivatorUtilitiesConstructor] // Constructor được DI Container gọi [DI]
        public frmCustomer(ICustomerService customerService)
        {
            _customerService = customerService;
            InitializeComponent();
            if (!AsyncUiHelper.IsInDesignMode(this)) UiTheme.InitGrids(dgvCustomers, dgvRentalHistory); // Cấu hình 2 lưới
        }

        private async void frmCustomer_Load(object? sender, EventArgs e) // [EVENT] [ASYNC] Nạp danh sách khách hàng lúc mở form
        {
            if (!AsyncUiHelper.IsInDesignMode(this) && _customerService != null)
                await AsyncUiHelper.RunAsync(this, LoadCustomersAsync);
        }

        private async Task LoadCustomersAsync() // Tải danh sách khách hàng & lịch sử của khách đầu tiên
        {
            _isLoading = true;
            try
            {
                var list = await _customerService.GetAllAsync(txtSearchCustomer.Text);
                dgvCustomers.DataSource = list;
                lblCusGridTitle.Text = $"Danh sách Khách hàng ({list.Count})";
            }
            finally { _isLoading = false; }

            if (dgvCustomers.CurrentRow?.DataBoundItem is CustomerDto c) // Có khách đang chọn -> đổ editor + nạp lịch sử
            {
                PopulateEditor(c);
                await LoadHistoryAsync(c);
            }
            else // Không có kết quả tìm kiếm -> xóa lưới lịch sử
            {
                dgvRentalHistory.DataSource = Array.Empty<CustomerRentalHistoryDto>();
                lblHistoryHeader.Text = "Lịch sử thuê thiết bị của khách hàng";
            }
        }

        private void PopulateEditor(CustomerDto c) // Đổ thông tin khách lên ô nhập
        {
            errProvider.Clear();
            _selectedId = c.CustomerId;
            txtFullName.Text = c.FullName;
            txtPhone.Text = c.Phone;
            txtIdentityCard.Text = c.IdentityCard;
            txtAddress.Text = c.Address ?? "";
        }

        private async Task LoadHistoryAsync(CustomerDto c) // [CN3] Nạp lịch sử thuê nối 4 bảng xuống lưới dưới
        {
            var hist = await _customerService.GetCustomerRentalHistoryAsync(c.CustomerId);
            dgvRentalHistory.DataSource = hist;
            lblHistoryHeader.Text = $"Lịch sử thuê thiết bị của '{c.FullName}' ({hist.Count} phiếu thuê)";
        }

        private void ClearForm() // Xóa trắng form để thêm khách mới
        {
            errProvider.Clear();
            _selectedId = null;
            txtFullName.Clear(); txtPhone.Clear(); txtIdentityCard.Clear(); txtAddress.Clear();
            txtFullName.Focus();
        }

        private CustomerDto ReadForm(int id) => new() // Gom dữ liệu từ ô nhập -> CustomerDto
        {
            CustomerId = id, FullName = txtFullName.Text, Phone = txtPhone.Text,
            IdentityCard = txtIdentityCard.Text, Address = txtAddress.Text
        };

        // --- Helper dùng chung cho Thêm / Sửa / Xóa khách hàng ---
        private Task RunCrudAsync(Func<Task<ServiceResult>> op, bool clearOnOk, string failTitle) =>
            AsyncUiHelper.RunAsync(this, async () =>
            {
                var res = await op();
                if (!res.Success)
                {
                    UiTheme.ApplyErrors(errProvider, res, ("FullName", txtFullName), ("Phone", txtPhone), ("IdentityCard", txtIdentityCard));
                    UiTheme.Msg(this, res.Message, failTitle, MessageBoxIcon.Warning);
                    return;
                }
                await LoadCustomersAsync(); // Tải lại danh sách
                if (clearOnOk) ClearForm();
                UiTheme.Msg(this, res.Message, "Thành công");
            }, btnCusAdd, btnCusUpdate, btnCusDelete);

        // --- [EVENT] Chọn khách hàng -> cập nhật form & nạp lịch sử thuê bất đồng bộ ---
        private async void dgvCustomers_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvCustomers.CurrentRow?.DataBoundItem is not CustomerDto c) return;
            PopulateEditor(c);
            await AsyncUiHelper.RunAsync(this, () => LoadHistoryAsync(c));
        }

        private async void btnCusAdd_Click(object? sender, EventArgs e) =>
            await RunCrudAsync(async () => await _customerService.CreateAsync(ReadForm(0)), true, "Kiểm tra dữ liệu");

        private async void btnCusUpdate_Click(object? sender, EventArgs e)
        {
            if (!_selectedId.HasValue) { UiTheme.Msg(this, "Vui lòng chọn khách hàng cần cập nhật.", "Thông báo"); return; }
            await RunCrudAsync(async () => await _customerService.UpdateAsync(ReadForm(_selectedId.Value)), false, "Kiểm tra dữ liệu");
        }

        private async void btnCusDelete_Click(object? sender, EventArgs e)
        {
            if (!_selectedId.HasValue) { UiTheme.Msg(this, "Vui lòng chọn khách hàng cần xóa.", "Thông báo"); return; }
            if (!UiTheme.Confirm(this, $"Bạn có chắc chắn muốn xóa khách hàng '{txtFullName.Text}'?", "Xác nhận xóa")) return;
            await RunCrudAsync(() => _customerService.DeleteAsync(_selectedId.Value), true, "Không thể xóa");
        }

        private void btnCusClear_Click(object? sender, EventArgs e) => ClearForm();
        private async void btnSearchCustomer_Click(object? sender, EventArgs e) => await AsyncUiHelper.RunAsync(this, LoadCustomersAsync, btnSearchCustomer);
        private async void btnClearSearchCustomer_Click(object? sender, EventArgs e)
        {
            txtSearchCustomer.Clear();
            await AsyncUiHelper.RunAsync(this, LoadCustomersAsync, btnSearchCustomer, btnClearSearchCustomer);
        }
        private async void txtSearchCustomer_KeyDown(object? sender, KeyEventArgs e) // Enter để tìm nhanh
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await AsyncUiHelper.RunAsync(this, LoadCustomersAsync, btnSearchCustomer); }
        }
        private void dgvRentalHistory_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) => // Tô màu badge trạng thái đơn
            UiTheme.FormatStatusColumn(dgvRentalHistory, e, "colHistoryStatus");
    }
}
