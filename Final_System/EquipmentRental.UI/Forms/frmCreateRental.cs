// [UI] [DI] [ASYNC] [EVENT] [TRANSACTION] [CN4] Form Lập Phiếu thuê thiết bị, giỏ hàng BindingList & thu tiền cọc
using System.ComponentModel;
using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.UI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace EquipmentRental.UI.Forms
{
    public partial class frmCreateRental : Form
    {
        // Dòng thiết bị trong giỏ tạm (chỉ tồn tại trên UI trước khi bấm Lưu phiếu thuê)
        private sealed class CartLineItem
        {
            public int EquipmentId { get; set; } // ID thiết bị
            public string Code { get; set; } = ""; // Mã thiết bị (khớp DataPropertyName colCartCode)
            public string Name { get; set; } = ""; // Tên thiết bị
            public int Quantity { get; set; } // Số lượng khách muốn thuê
            public decimal DailyRate { get; set; } // Đơn giá ngày để ước tính tiền thuê
            public decimal UnitDeposit { get; set; } // Cọc trên 1 đơn vị
            public decimal TotalDeposit => Quantity * UnitDeposit; // Cọc của dòng (khớp colCartTotalDeposit)
            public string? Note { get; set; } // Ghi chú riêng của dòng
        }

        private readonly IRentalService _rentalService = null!; // Service lập phiếu thuê (Transaction 4 bảng) [DI]
        private readonly IEquipmentService _equipmentService = null!; // Service tra cứu thiết bị sẵn sàng [DI]
        private readonly ICustomerService _customerService = null!; // Service nạp dropdown khách hàng [DI]
        private readonly BindingList<CartLineItem> _cart = []; // BindingList tự thông báo cập nhật lại dgvCart khi thêm/xóa

        public frmCreateRental() => InitializeComponent(); // Constructor rỗng cho WinForms Designer

        [ActivatorUtilitiesConstructor] // Constructor được DI Container gọi [DI]
        public frmCreateRental(IRentalService rentalService, IEquipmentService equipmentService, ICustomerService customerService)
        {
            (_rentalService, _equipmentService, _customerService) = (rentalService, equipmentService, customerService);
            InitializeComponent();
            if (!AsyncUiHelper.IsInDesignMode(this))
            {
                UiTheme.InitGrids(dgvAvailable, dgvCart);
                cboPaymentMethod.SelectedIndex = 0; // Mặc định "Tiền mặt"
                dtpRentDate.Value = DateTime.Today;
                dtpExpectedReturnDate.Value = DateTime.Today.AddDays(3); // Mặc định hẹn trả sau 3 ngày
                dgvCart.DataSource = _cart; // Gắn giỏ hàng với lưới
                UpdateTotals(); // Khởi tạo nhãn tổng tiền
            }
        }

        private async void frmCreateRental_Load(object? sender, EventArgs e) // [EVENT] [ASYNC] Tự sinh mã phiếu, nạp khách & thiết bị rảnh
        {
            if (!AsyncUiHelper.IsInDesignMode(this) && _rentalService != null)
                await AsyncUiHelper.RunAsync(this, LoadInitialDataAsync);
        }

        private async Task LoadInitialDataAsync()
        {
            txtOrderCode.Text = await _rentalService.GenerateNextOrderCodeAsync(); // Sinh mã PT-yyyyMMdd-xxx
            cboCustomer.DataSource = await _customerService.GetAllAsync();
            cboCustomer.DisplayMember = nameof(CustomerDto.FullName);
            cboCustomer.ValueMember = nameof(CustomerDto.CustomerId);
            await LoadAvailableEquipmentsAsync();
        }

        private async Task LoadAvailableEquipmentsAsync() => // Chỉ hiển thị thiết bị "Sẵn sàng" và tồn > 0
            dgvAvailable.DataSource = await _equipmentService.GetAvailableEquipmentsAsync(
                new EquipmentFilterDto { Keyword = txtSearchAvail.Text, OnlyAvailable = true });

        private void dgvAvailable_SelectionChanged(object? sender, EventArgs e) // [EVENT] Giới hạn số lượng tối đa theo tồn kho thiết bị đang chọn
        {
            if (dgvAvailable.CurrentRow?.DataBoundItem is not EquipmentDto eq) return;
            nudRentQty.Maximum = Math.Max(1, eq.AvailableQty);
            nudRentQty.Value = 1;
        }

        private void btnAddToCart_Click(object? sender, EventArgs e) // [EVENT] Thêm thiết bị vào giỏ hàng (cộng dồn nếu đã có)
        {
            if (dgvAvailable.CurrentRow?.DataBoundItem is not EquipmentDto eq)
            { UiTheme.Msg(this, "Vui lòng chọn một thiết bị đang sẵn sàng.", "Thông báo"); return; }

            int qty = (int)nudRentQty.Value;
            var existing = _cart.FirstOrDefault(x => x.EquipmentId == eq.EquipmentId); // Kiểm tra thiết bị đã có trong giỏ chưa
            int inCart = existing?.Quantity ?? 0;
            if (inCart + qty > eq.AvailableQty) // Chặn vượt tồn khả dụng
            { UiTheme.Msg(this, $"Thiết bị '{eq.Name}' chỉ còn {eq.AvailableQty} đơn vị khả dụng (đã chọn {inCart}).", "Vượt quá tồn kho", MessageBoxIcon.Warning); return; }

            string? note = string.IsNullOrWhiteSpace(txtItemNote.Text) ? null : txtItemNote.Text.Trim();
            if (existing != null) { existing.Quantity += qty; if (note != null) existing.Note = note; _cart.ResetBindings(); } // ResetBindings để cập nhật lại cột TotalDeposit
            else _cart.Add(new CartLineItem { EquipmentId = eq.EquipmentId, Code = eq.Code, Name = eq.Name, Quantity = qty, DailyRate = eq.DailyRate, UnitDeposit = eq.DepositAmount, Note = note });

            txtItemNote.Clear();
            UpdateTotals(); // Tính lại tổng cọc & tiền thuê ước tính
        }

        private void btnRemoveItem_Click(object? sender, EventArgs e) // Xóa 1 dòng đang chọn khỏi giỏ
        {
            if (dgvCart.CurrentRow?.DataBoundItem is CartLineItem item) { _cart.Remove(item); UpdateTotals(); }
        }

        private void btnClearCart_Click(object? sender, EventArgs e) { _cart.Clear(); UpdateTotals(); } // Xóa sạch giỏ
        private void RentalDates_ValueChanged(object? sender, EventArgs e) => UpdateTotals(); // Đổi ngày -> cập nhật ước tính ngay

        private void UpdateTotals() // Tính nhanh số ngày, tổng tiền cọc và tiền thuê dự kiến trên UI
        {
            int days = Math.Max(1, (dtpExpectedReturnDate.Value.Date - dtpRentDate.Value.Date).Days); // Tối thiểu 1 ngày
            lblDayCount.Text = $"Số ngày dự kiến: {days} ngày";
            lblSummaryDeposit.Text = $"Tổng tiền cọc thu ngay: {UiTheme.FormatVnd(_cart.Sum(i => i.TotalDeposit))}";
            lblSummaryEstimate.Text = $"Tiền thuê dự kiến ({days} ngày): {UiTheme.FormatVnd(_cart.Sum(i => i.Quantity * i.DailyRate * days))}";
        }

        // --- [EVENT] [TRANSACTION] [ASYNC] Lưu phiếu thuê (trừ kho + tạo đơn + chi tiết + thu cọc) ---
        private async void btnSaveRental_Click(object? sender, EventArgs e)
        {
            errProvider.Clear();
            if (cboCustomer.SelectedValue is not int customerId || customerId <= 0) // Validate sơ bộ phía UI
            {
                errProvider.SetError(cboCustomer, "Vui lòng chọn khách hàng.");
                UiTheme.Msg(this, "Vui lòng chọn khách hàng thuê thiết bị.", "Thiếu thông tin", MessageBoxIcon.Warning);
                return;
            }
            if (dtpExpectedReturnDate.Value.Date < dtpRentDate.Value.Date)
            {
                errProvider.SetError(dtpExpectedReturnDate, "Ngày hẹn trả phải lớn hơn hoặc bằng ngày thuê.");
                UiTheme.Msg(this, "Ngày hẹn trả phải lớn hơn hoặc bằng ngày thuê.", "Ngày không hợp lệ", MessageBoxIcon.Warning);
                return;
            }
            if (_cart.Count == 0)
            { UiTheme.Msg(this, "Vui lòng thêm ít nhất 1 thiết bị vào phiếu thuê.", "Giỏ thiết bị trống", MessageBoxIcon.Warning); return; }

            await AsyncUiHelper.RunAsync(this, async () =>
            {
                var req = new RentalRequestDto // Đóng gói dữ liệu gửi sang tầng Business
                {
                    OrderCode = txtOrderCode.Text,
                    CustomerId = customerId,
                    RentDate = dtpRentDate.Value,
                    ExpectedReturnDate = dtpExpectedReturnDate.Value,
                    PaymentMethod = cboPaymentMethod.SelectedItem?.ToString() ?? "Tiền mặt",
                    PaymentNote = txtPaymentNote.Text,
                    Items = _cart.Select(i => new RentalRequestItemDto { EquipmentId = i.EquipmentId, Quantity = i.Quantity, Note = i.Note }).ToList()
                };
                var res = await _rentalService.CreateRentalAsync(req); // Chạy Transaction 4 bảng
                if (!res.Success)
                {
                    UiTheme.ApplyErrors(errProvider, res, ("OrderCode", txtOrderCode), ("CustomerId", cboCustomer), ("ExpectedReturnDate", dtpExpectedReturnDate));
                    UiTheme.Msg(this, res.Message, "Không thể lập phiếu thuê", MessageBoxIcon.Warning);
                    return;
                }
                _cart.Clear(); txtPaymentNote.Clear(); UpdateTotals(); // Reset giỏ sau khi lập phiếu thành công
                txtOrderCode.Text = await _rentalService.GenerateNextOrderCodeAsync(); // Sinh mã phiếu tiếp theo
                await LoadAvailableEquipmentsAsync(); // Tải lại tồn kho mới sau khi đã trừ
                UiTheme.Msg(this, res.Message, "Lập phiếu thành công");
            }, btnSaveRental, btnAddToCart, btnSearchAvail);
        }

        private async void btnSearchAvail_Click(object? sender, EventArgs e) => await AsyncUiHelper.RunAsync(this, LoadAvailableEquipmentsAsync, btnSearchAvail);
        private async void txtSearchAvail_KeyDown(object? sender, KeyEventArgs e) // Enter để tìm thiết bị nhanh
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await AsyncUiHelper.RunAsync(this, LoadAvailableEquipmentsAsync, btnSearchAvail); }
        }
    }
}
