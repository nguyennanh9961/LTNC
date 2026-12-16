using System.ComponentModel;
using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.UI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace EquipmentRental.UI.Forms
{
    public partial class frmReturnRental : Form
    {
        private readonly IRentalService _rentalService = null!;

        private int? _selectedOrderId;
        private BindingList<RentalOrderDetailViewDto> _currentDetails = new();
        private bool _isLoading;

        public frmReturnRental()
        {
            InitializeComponent();
        }

        [ActivatorUtilitiesConstructor]
        public frmReturnRental(IRentalService rentalService)
        {
            _rentalService = rentalService;
            InitializeComponent();

            if (!AsyncUiHelper.IsInDesignMode(this))
            {
                UiTheme.EnableDoubleBuffering(dgvActiveOrders);
                UiTheme.EnableDoubleBuffering(dgvOrderDetails);
                dgvActiveOrders.AutoGenerateColumns = false;
                dgvOrderDetails.AutoGenerateColumns = false;
                cboOrderStatusFilter.SelectedIndex = 0;
                cboReturnPaymentMethod.SelectedIndex = 0;
                dtpActualReturnDate.Value = DateTime.Today;
            }
        }

        private async void frmReturnRental_Load(object? sender, EventArgs e)
        {
            if (AsyncUiHelper.IsInDesignMode(this) || _rentalService == null) return;
            await AsyncUiHelper.RunAsync(this, LoadActiveOrdersAsync);
        }

        private async Task LoadActiveOrdersAsync()
        {
            _isLoading = true;
            try
            {
                string? status = cboOrderStatusFilter.SelectedItem?.ToString();
                List<RentalOrderSummaryDto> orders = await _rentalService.GetActiveOrdersAsync(txtOrderSearch.Text, status);
                dgvActiveOrders.DataSource = orders;
                lblOrdersTitle.Text = $"1. Phiếu đang thuê ({orders.Count} phiếu)";
            }
            finally
            {
                _isLoading = false;
            }

            if (dgvActiveOrders.CurrentRow?.DataBoundItem is RentalOrderSummaryDto order)
            {
                await LoadSelectedOrderDetailsAsync(order);
            }
            else
            {
                _selectedOrderId = null;
                _currentDetails = new BindingList<RentalOrderDetailViewDto>();
                dgvOrderDetails.DataSource = _currentDetails;
                ResetPreviewLabels();
            }
        }

        private async Task LoadSelectedOrderDetailsAsync(RentalOrderSummaryDto order)
        {
            errProvider.Clear();
            _selectedOrderId = order.RentalOrderId;
            List<RentalOrderDetailViewDto> details = await _rentalService.GetOrderDetailsAsync(order.RentalOrderId);
            _currentDetails = new BindingList<RentalOrderDetailViewDto>(details);
            dgvOrderDetails.DataSource = _currentDetails;

            if (dtpActualReturnDate.Value.Date < order.RentDate.Date)
            {
                _isLoading = true;
                try
                {
                    dtpActualReturnDate.Value = DateTime.Today >= order.RentDate.Date ? DateTime.Today : order.RentDate.Date;
                }
                finally
                {
                    _isLoading = false;
                }
            }

            await RecalculatePreviewAsync();
        }

        private async Task RecalculatePreviewAsync()
        {
            if (!_selectedOrderId.HasValue)
            {
                ResetPreviewLabels();
                return;
            }

            errProvider.Clear();
            List<ReturnDetailDamageDto> damages = _currentDetails.Select(d => new ReturnDetailDamageDto
            {
                DetailId = d.DetailId,
                DamageFee = Math.Max(0m, d.DamageFee),
                Note = d.Note
            }).ToList();

            ServiceResult<ReturnCalculationDto> calcResult = await _rentalService.CalculateReturnPreviewAsync(
                _selectedOrderId.Value,
                dtpActualReturnDate.Value,
                damages);

            if (!calcResult.Success || calcResult.Data == null)
            {
                if (calcResult.FieldErrors.TryGetValue("ActualReturnDate", out string? dtErr))
                {
                    errProvider.SetError(dtpActualReturnDate, dtErr);
                }
                ResetPreviewLabels();
                return;
            }

            ReturnCalculationDto c = calcResult.Data;
            lblCalcDays.Text = $"Số ngày thuê: {c.RentalDays} | Quá hạn: {c.OverdueDays} ngày";
            lblCalcBaseRent.Text = $"Tiền thuê cơ bản: {UiTheme.FormatVnd(c.BaseRentalFee)}";
            lblCalcOverdueFee.Text = $"Phụ phí quá hạn (50%/ngày): {UiTheme.FormatVnd(c.OverdueFee)}";
            lblCalcDamageFee.Text = $"Tổng phí hư hỏng: {UiTheme.FormatVnd(c.TotalDamageFee)}";
            lblCalcGrandTotal.Text = $"Tổng chi phí thuê: {UiTheme.FormatVnd(c.GrandTotal)}";
            lblCalcDeposit.Text = $"Tiền cọc đã thu: {UiTheme.FormatVnd(c.TotalDeposit)}";

            if (c.NetAmount < 0)
            {
                pnlNetBanner.BackColor = UiTheme.SuccessBg;
                lblNetAction.ForeColor = UiTheme.SuccessText;
                lblNetAmount.ForeColor = UiTheme.SuccessText;
                lblNetAction.Text = "HOÀN CỌC LẠI CHO KHÁCH";
            }
            else if (c.NetAmount > 0)
            {
                pnlNetBanner.BackColor = UiTheme.WarningBg;
                lblNetAction.ForeColor = UiTheme.WarningText;
                lblNetAmount.ForeColor = UiTheme.WarningText;
                lblNetAction.Text = "KHÁCH CẦN THANH TOÁN THÊM";
            }
            else
            {
                pnlNetBanner.BackColor = UiTheme.InfoBg;
                lblNetAction.ForeColor = UiTheme.InfoText;
                lblNetAmount.ForeColor = UiTheme.InfoText;
                lblNetAction.Text = "TIỀN CỌC VỪA ĐỦ (KHÔNG PHÁT SINH)";
            }

            lblNetAmount.Text = UiTheme.FormatVnd(c.SettlementAmount);
        }

        private void ResetPreviewLabels()
        {
            lblCalcDays.Text = "Số ngày thuê: 0 | Quá hạn: 0 ngày";
            lblCalcBaseRent.Text = "Tiền thuê cơ bản: 0 đ";
            lblCalcOverdueFee.Text = "Phụ phí quá hạn (50%/ngày): 0 đ";
            lblCalcDamageFee.Text = "Tổng phí hư hỏng: 0 đ";
            lblCalcGrandTotal.Text = "Tổng chi phí thuê: 0 đ";
            lblCalcDeposit.Text = "Tiền cọc đã thu: 0 đ";
            pnlNetBanner.BackColor = UiTheme.MutedBg;
            lblNetAction.ForeColor = UiTheme.TextSecondary;
            lblNetAmount.ForeColor = UiTheme.TextPrimary;
            lblNetAction.Text = "ĐỐI TRỪ TIỀN CỌC";
            lblNetAmount.Text = "0 đ";
        }

        private async void dgvActiveOrders_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvActiveOrders.CurrentRow?.DataBoundItem is not RentalOrderSummaryDto order) return;
            await AsyncUiHelper.RunAsync(this, () => LoadSelectedOrderDetailsAsync(order));
        }

        private async void dtpActualReturnDate_ValueChanged(object? sender, EventArgs e)
        {
            if (_isLoading || !_selectedOrderId.HasValue) return;
            await AsyncUiHelper.RunAsync(this, RecalculatePreviewAsync);
        }

        private async void dgvOrderDetails_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (_isLoading) return;
            await AsyncUiHelper.RunAsync(this, RecalculatePreviewAsync);
        }

        private void dgvOrderDetails_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            MessageBox.Show(this, "Vui lòng nhập số tiền hợp lệ cho cột Phí hư hỏng.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private async void btnConfirmReturn_Click(object? sender, EventArgs e)
        {
            if (!_selectedOrderId.HasValue)
            {
                MessageBox.Show(this, "Vui lòng chọn một phiếu thuê để thực hiện trả thiết bị.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(
                    this,
                    "Xác nhận hoàn tất trả thiết bị, cộng lại tồn kho và ghi nhận giao dịch tất toán?",
                    "Xác nhận Trả thiết bị",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            await AsyncUiHelper.RunAsync(this, async () =>
            {
                var request = new ReturnRequestDto
                {
                    RentalOrderId = _selectedOrderId.Value,
                    ActualReturnDate = dtpActualReturnDate.Value,
                    PaymentMethod = cboReturnPaymentMethod.SelectedItem?.ToString() ?? "Tiền mặt",
                    Note = txtReturnNote.Text,
                    DetailDamages = _currentDetails.Select(d => new ReturnDetailDamageDto
                    {
                        DetailId = d.DetailId,
                        DamageFee = d.DamageFee,
                        Note = d.Note
                    }).ToList()
                };

                ServiceResult<RentalOrderSummaryDto> result = await _rentalService.ProcessReturnAsync(request);
                if (!result.Success)
                {
                    if (result.FieldErrors.TryGetValue("ActualReturnDate", out string? dtErr))
                    {
                        errProvider.SetError(dtpActualReturnDate, dtErr);
                    }
                    MessageBox.Show(this, result.Message, "Không thể tất toán", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                txtReturnNote.Clear();
                await LoadActiveOrdersAsync();
                MessageBox.Show(this, result.Message, "Hoàn tất trả thiết bị", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }, btnConfirmReturn, btnOrderSearch);
        }

        private async void btnOrderSearch_Click(object? sender, EventArgs e)
        {
            await AsyncUiHelper.RunAsync(this, LoadActiveOrdersAsync, btnOrderSearch);
        }

        private async void cboOrderStatusFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoading) return;
            await AsyncUiHelper.RunAsync(this, LoadActiveOrdersAsync);
        }

        private async void txtOrderSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await AsyncUiHelper.RunAsync(this, LoadActiveOrdersAsync, btnOrderSearch);
            }
        }

        private void dgvActiveOrders_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvActiveOrders.Columns[e.ColumnIndex].Name == "colOrderStatus" && e.Value != null)
            {
                UiTheme.ApplyStatusBadgeStyle(e.CellStyle!, e.Value.ToString());
            }
        }
    }
}
