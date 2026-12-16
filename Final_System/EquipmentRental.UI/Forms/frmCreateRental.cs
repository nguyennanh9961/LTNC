using System.ComponentModel;
using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.UI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace EquipmentRental.UI.Forms
{
    public partial class frmCreateRental : Form
    {
        private sealed class CartLineItem
        {
            public int EquipmentId { get; set; }
            public string Code { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public int MaxAvailable { get; set; }
            public decimal DailyRate { get; set; }
            public decimal UnitDeposit { get; set; }
            public decimal TotalDeposit => Quantity * UnitDeposit;
            public string? Note { get; set; }
        }

        private readonly IRentalService _rentalService = null!;
        private readonly IEquipmentService _equipmentService = null!;
        private readonly ICustomerService _customerService = null!;

        private readonly BindingList<CartLineItem> _cart = new();

        public frmCreateRental()
        {
            InitializeComponent();
        }

        [ActivatorUtilitiesConstructor]
        public frmCreateRental(
            IRentalService rentalService,
            IEquipmentService equipmentService,
            ICustomerService customerService)
        {
            _rentalService = rentalService;
            _equipmentService = equipmentService;
            _customerService = customerService;

            InitializeComponent();

            if (!AsyncUiHelper.IsInDesignMode(this))
            {
                UiTheme.EnableDoubleBuffering(dgvAvailable);
                UiTheme.EnableDoubleBuffering(dgvCart);
                dgvAvailable.AutoGenerateColumns = false;
                dgvCart.AutoGenerateColumns = false;
                cboPaymentMethod.SelectedIndex = 0;
                dtpRentDate.Value = DateTime.Today;
                dtpExpectedReturnDate.Value = DateTime.Today.AddDays(3);
                dgvCart.DataSource = _cart;
                UpdateTotals();
            }
        }

        private async void frmCreateRental_Load(object? sender, EventArgs e)
        {
            if (AsyncUiHelper.IsInDesignMode(this) || _rentalService == null) return;
            await AsyncUiHelper.RunAsync(this, LoadInitialDataAsync);
        }

        private async Task LoadInitialDataAsync()
        {
            txtOrderCode.Text = await _rentalService.GenerateNextOrderCodeAsync();

            List<CustomerDto> customers = await _customerService.GetAllAsync();
            cboCustomer.DataSource = customers;
            cboCustomer.DisplayMember = nameof(CustomerDto.FullName);
            cboCustomer.ValueMember = nameof(CustomerDto.CustomerId);

            await LoadAvailableEquipmentsAsync();
        }

        private async Task LoadAvailableEquipmentsAsync()
        {
            var filter = new EquipmentFilterDto
            {
                Keyword = txtSearchAvail.Text,
                OnlyAvailable = true
            };
            List<EquipmentDto> items = await _equipmentService.GetAvailableEquipmentsAsync(filter);
            dgvAvailable.DataSource = items;
        }

        private void dgvAvailable_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvAvailable.CurrentRow?.DataBoundItem is not EquipmentDto eq) return;
            nudRentQty.Maximum = Math.Max(1, eq.AvailableQty);
            nudRentQty.Value = 1;
        }

        private void btnAddToCart_Click(object? sender, EventArgs e)
        {
            if (dgvAvailable.CurrentRow?.DataBoundItem is not EquipmentDto eq)
            {
                MessageBox.Show(this, "Vui lòng chọn một thiết bị đang sẵn sàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int qtyToAdd = (int)nudRentQty.Value;
            CartLineItem? existing = _cart.FirstOrDefault(x => x.EquipmentId == eq.EquipmentId);
            int currentInCart = existing?.Quantity ?? 0;

            if (currentInCart + qtyToAdd > eq.AvailableQty)
            {
                MessageBox.Show(
                    this,
                    $"Thiết bị '{eq.Name}' chỉ còn {eq.AvailableQty} đơn vị khả dụng (đã chọn {currentInCart}).",
                    "Vượt quá tồn kho",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (existing != null)
            {
                existing.Quantity += qtyToAdd;
                if (!string.IsNullOrWhiteSpace(txtItemNote.Text))
                {
                    existing.Note = txtItemNote.Text.Trim();
                }
                _cart.ResetBindings();
            }
            else
            {
                _cart.Add(new CartLineItem
                {
                    EquipmentId = eq.EquipmentId,
                    Code = eq.Code,
                    Name = eq.Name,
                    Quantity = qtyToAdd,
                    MaxAvailable = eq.AvailableQty,
                    DailyRate = eq.DailyRate,
                    UnitDeposit = eq.DepositAmount,
                    Note = string.IsNullOrWhiteSpace(txtItemNote.Text) ? null : txtItemNote.Text.Trim()
                });
            }

            txtItemNote.Clear();
            UpdateTotals();
        }

        private void btnRemoveItem_Click(object? sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is not CartLineItem item) return;
            _cart.Remove(item);
            UpdateTotals();
        }

        private void btnClearCart_Click(object? sender, EventArgs e)
        {
            _cart.Clear();
            UpdateTotals();
        }

        private void RentalDates_ValueChanged(object? sender, EventArgs e)
        {
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            int days = Math.Max(1, (dtpExpectedReturnDate.Value.Date - dtpRentDate.Value.Date).Days);
            lblDayCount.Text = $"Số ngày dự kiến: {days} ngày";

            decimal totalDeposit = _cart.Sum(i => i.TotalDeposit);
            decimal estRent = _cart.Sum(i => i.Quantity * i.DailyRate * days);

            lblSummaryDeposit.Text = $"Tổng tiền cọc thu ngay: {UiTheme.FormatVnd(totalDeposit)}";
            lblSummaryEstimate.Text = $"Tiền thuê dự kiến ({days} ngày): {UiTheme.FormatVnd(estRent)}";
        }

        private async void btnSaveRental_Click(object? sender, EventArgs e)
        {
            errProvider.Clear();

            if (cboCustomer.SelectedValue is not int customerId || customerId <= 0)
            {
                errProvider.SetError(cboCustomer, "Vui lòng chọn khách hàng.");
                MessageBox.Show(this, "Vui lòng chọn khách hàng thuê thiết bị.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpExpectedReturnDate.Value.Date < dtpRentDate.Value.Date)
            {
                errProvider.SetError(dtpExpectedReturnDate, "Ngày hẹn trả phải lớn hơn hoặc bằng ngày thuê.");
                MessageBox.Show(this, "Ngày hẹn trả phải lớn hơn hoặc bằng ngày thuê.", "Ngày không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_cart.Count == 0)
            {
                MessageBox.Show(this, "Vui lòng thêm ít nhất 1 thiết bị vào phiếu thuê.", "Giỏ thiết bị trống", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await AsyncUiHelper.RunAsync(this, async () =>
            {
                var request = new RentalRequestDto
                {
                    OrderCode = txtOrderCode.Text,
                    CustomerId = customerId,
                    RentDate = dtpRentDate.Value,
                    ExpectedReturnDate = dtpExpectedReturnDate.Value,
                    PaymentMethod = cboPaymentMethod.SelectedItem?.ToString() ?? "Tiền mặt",
                    PaymentNote = txtPaymentNote.Text,
                    Items = _cart.Select(i => new RentalRequestItemDto
                    {
                        EquipmentId = i.EquipmentId,
                        Quantity = i.Quantity,
                        Note = i.Note
                    }).ToList()
                };

                ServiceResult<RentalOrderSummaryDto> result = await _rentalService.CreateRentalAsync(request);
                if (!result.Success)
                {
                    if (result.FieldErrors.TryGetValue("OrderCode", out string? codeErr)) errProvider.SetError(txtOrderCode, codeErr);
                    if (result.FieldErrors.TryGetValue("CustomerId", out string? cusErr)) errProvider.SetError(cboCustomer, cusErr);
                    if (result.FieldErrors.TryGetValue("ExpectedReturnDate", out string? dtErr)) errProvider.SetError(dtpExpectedReturnDate, dtErr);
                    MessageBox.Show(this, result.Message, "Không thể lập phiếu thuê", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _cart.Clear();
                txtPaymentNote.Clear();
                UpdateTotals();
                txtOrderCode.Text = await _rentalService.GenerateNextOrderCodeAsync();
                await LoadAvailableEquipmentsAsync();

                MessageBox.Show(this, result.Message, "Lập phiếu thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }, btnSaveRental, btnAddToCart, btnSearchAvail);
        }

        private async void btnSearchAvail_Click(object? sender, EventArgs e)
        {
            await AsyncUiHelper.RunAsync(this, LoadAvailableEquipmentsAsync, btnSearchAvail);
        }

        private async void txtSearchAvail_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await AsyncUiHelper.RunAsync(this, LoadAvailableEquipmentsAsync, btnSearchAvail);
            }
        }
    }
}
