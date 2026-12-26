// [UI] [DI] [ASYNC] [EVENT] [TRANSACTION] [CN5] Form Trả thiết bị, nhập phí hư hỏng, đối trừ cọc & tất toán
using System.ComponentModel;
using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.UI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace EquipmentRental.UI.Forms
{
    public partial class frmReturnRental : Form
    {
        private readonly IRentalService _rentalService = null!; // Service xử lý trả thiết bị & Transaction [DI]
        private int? _selectedOrderId; // ID phiếu thuê đang chọn trả
        private BindingList<RentalOrderDetailViewDto> _details = []; // Danh sách thiết bị của phiếu (cho phép sửa DamageFee/Note trực tiếp)
        private bool _isLoading; // Cờ chặn SelectionChanged / ValueChanged bắn chồng khi đang nạp dữ liệu

        public frmReturnRental() => InitializeComponent(); // Constructor rỗng cho WinForms Designer

        [ActivatorUtilitiesConstructor] // Constructor được DI Container gọi [DI]
        public frmReturnRental(IRentalService rentalService)
        {
            _rentalService = rentalService;
            InitializeComponent();
            if (!AsyncUiHelper.IsInDesignMode(this))
            {
                UiTheme.InitGrids(dgvActiveOrders, dgvOrderDetails);
                cboOrderStatusFilter.SelectedIndex = cboReturnPaymentMethod.SelectedIndex = 0; // Mặc định "Tất cả" & "Tiền mặt"
                dtpActualReturnDate.Value = DateTime.Today;
            }
        }

        private async void frmReturnRental_Load(object? sender, EventArgs e) // [EVENT] [ASYNC] Nạp các phiếu chưa trả
        {
            if (!AsyncUiHelper.IsInDesignMode(this) && _rentalService != null)
                await AsyncUiHelper.RunAsync(this, LoadActiveOrdersAsync);
        }

        private async Task LoadActiveOrdersAsync() // Nạp danh sách phiếu Đang thuê / Quá hạn
        {
            _isLoading = true;
            try
            {
                var orders = await _rentalService.GetActiveOrdersAsync(txtOrderSearch.Text, cboOrderStatusFilter.SelectedItem?.ToString());
                dgvActiveOrders.DataSource = orders;
                lblOrdersTitle.Text = $"1. Phiếu đang thuê ({orders.Count} phiếu)";
            }
            finally { _isLoading = false; }

            if (dgvActiveOrders.CurrentRow?.DataBoundItem is RentalOrderSummaryDto order)
                await LoadOrderDetailsAsync(order); // Nạp chi tiết phiếu đầu tiên
            else
            {
                _selectedOrderId = null;
                dgvOrderDetails.DataSource = _details = [];
                ResetPreviewLabels(); // Không còn phiếu nào thì reset bảng tính
            }
        }

        private async Task LoadOrderDetailsAsync(RentalOrderSummaryDto order) // Nạp danh sách thiết bị & tự chỉnh ngày trả nếu nhỏ hơn ngày thuê
        {
            errProvider.Clear();
            _selectedOrderId = order.RentalOrderId;
            dgvOrderDetails.DataSource = _details = new BindingList<RentalOrderDetailViewDto>(await _rentalService.GetOrderDetailsAsync(order.RentalOrderId));

            if (dtpActualReturnDate.Value.Date < order.RentDate.Date) // Tránh ngày trả cũ không hợp lệ với đơn vừa chọn
            {
                _isLoading = true; // Tạm tắt ValueChanged để không gọi RecalculatePreviewAsync 2 lần liên tiếp
                try { dtpActualReturnDate.Value = DateTime.Today >= order.RentDate.Date ? DateTime.Today : order.RentDate.Date; }
                finally { _isLoading = false; }
            }
            await RecalculatePreviewAsync(); // Tính nháp tiền thuê ngay sau khi nạp chi tiết
        }

        // --- Gọi Business tính nháp tiền thuê, phụ phí trễ, phí hư hỏng và cập nhật banner đối trừ cọc ---
        private async Task RecalculatePreviewAsync()
        {
            if (!_selectedOrderId.HasValue) { ResetPreviewLabels(); return; }
            errProvider.Clear();
            var damages = _details.Select(d => new ReturnDetailDamageDto { DetailId = d.DetailId, DamageFee = Math.Max(0m, d.DamageFee), Note = d.Note });
            var res = await _rentalService.CalculateReturnPreviewAsync(_selectedOrderId.Value, dtpActualReturnDate.Value, damages);
            if (!res.Success || res.Data == null)
            {
                UiTheme.ApplyErrors(errProvider, res, ("ActualReturnDate", dtpActualReturnDate));
                ResetPreviewLabels();
                return;
            }

            var c = res.Data;
            lblCalcDays.Text = $"Số ngày thuê: {c.RentalDays} | Quá hạn: {c.OverdueDays} ngày";
            lblCalcBaseRent.Text = $"Tiền thuê cơ bản: {UiTheme.FormatVnd(c.BaseRentalFee)}";
            lblCalcOverdueFee.Text = $"Phụ phí quá hạn (50%/ngày): {UiTheme.FormatVnd(c.OverdueFee)}";
            lblCalcDamageFee.Text = $"Tổng phí hư hỏng: {UiTheme.FormatVnd(c.TotalDamageFee)}";
            lblCalcGrandTotal.Text = $"Tổng chi phí thuê: {UiTheme.FormatVnd(c.GrandTotal)}";
            lblCalcDeposit.Text = $"Tiền cọc đã thu: {UiTheme.FormatVnd(c.TotalDeposit)}";

            // Đổi màu banner theo dấu NetAmount (<0: hoàn cọc xanh | >0: thu thêm vàng | =0: vừa đủ xanh dương)
            var (bg, fg, text) = c.NetAmount switch
            {
                < 0 => (UiTheme.SuccessBg, UiTheme.SuccessText, "HOÀN CỌC LẠI CHO KHÁCH"),
                > 0 => (UiTheme.WarningBg, UiTheme.WarningText, "KHÁCH CẦN THANH TOÁN THÊM"),
                _ => (UiTheme.InfoBg, UiTheme.InfoText, "TIỀN CỌC VỪA ĐỦ (KHÔNG PHÁT SINH)")
            };
            SetBanner(bg, fg, fg, text, UiTheme.FormatVnd(c.SettlementAmount));
        }

        private void ResetPreviewLabels() // Đặt lại bảng tính về 0 đ
        {
            lblCalcDays.Text = "Số ngày thuê: 0 | Quá hạn: 0 ngày";
            lblCalcBaseRent.Text = "Tiền thuê cơ bản: 0 đ";
            lblCalcOverdueFee.Text = "Phụ phí quá hạn (50%/ngày): 0 đ";
            lblCalcDamageFee.Text = "Tổng phí hư hỏng: 0 đ";
            lblCalcGrandTotal.Text = "Tổng chi phí thuê: 0 đ";
            lblCalcDeposit.Text = "Tiền cọc đã thu: 0 đ";
            SetBanner(UiTheme.MutedBg, UiTheme.TextSecondary, UiTheme.TextPrimary, "ĐỐI TRỪ TIỀN CỌC", "0 đ");
        }

        private void SetBanner(Color bg, Color actionFg, Color amountFg, string actionText, string amountText) // Helper đổi màu & nội dung banner tất toán
        {
            pnlNetBanner.BackColor = bg;
            lblNetAction.ForeColor = actionFg;
            lblNetAmount.ForeColor = amountFg;
            lblNetAction.Text = actionText;
            lblNetAmount.Text = amountText;
        }

        // --- [EVENT] Tương tác chọn đơn / đổi ngày trả / sửa trực tiếp phí hư hỏng trên lưới ---
        private async void dgvActiveOrders_SelectionChanged(object? sender, EventArgs e)
        {
            if (!_isLoading && dgvActiveOrders.CurrentRow?.DataBoundItem is RentalOrderSummaryDto order)
                await AsyncUiHelper.RunAsync(this, () => LoadOrderDetailsAsync(order));
        }

        private async void dtpActualReturnDate_ValueChanged(object? sender, EventArgs e)
        {
            if (!_isLoading && _selectedOrderId.HasValue) await AsyncUiHelper.RunAsync(this, RecalculatePreviewAsync);
        }

        private async void dgvOrderDetails_CellEndEdit(object? sender, DataGridViewCellEventArgs e) // Sửa xong ô DamageFee -> tính lại tổng ngay
        {
            if (!_isLoading) await AsyncUiHelper.RunAsync(this, RecalculatePreviewAsync);
        }

        private void dgvOrderDetails_DataError(object? sender, DataGridViewDataErrorEventArgs e) // Chặn crash khi người dùng gõ chữ vào cột số DamageFee
        {
            e.ThrowException = false;
            UiTheme.Msg(this, "Vui lòng nhập số tiền hợp lệ cho cột Phí hư hỏng.", "Dữ liệu không hợp lệ", MessageBoxIcon.Warning);
        }

        // --- [EVENT] [TRANSACTION] [ASYNC] Xác nhận trả thiết bị & tất toán ---
        private async void btnConfirmReturn_Click(object? sender, EventArgs e)
        {
            if (!_selectedOrderId.HasValue) { UiTheme.Msg(this, "Vui lòng chọn một phiếu thuê để thực hiện trả thiết bị.", "Thông báo"); return; }
            if (!UiTheme.Confirm(this, "Xác nhận hoàn tất trả thiết bị, cộng lại tồn kho và ghi nhận giao dịch tất toán?", "Xác nhận Trả thiết bị")) return;

            await AsyncUiHelper.RunAsync(this, async () =>
            {
                var req = new ReturnRequestDto // Đóng gói dữ liệu gửi Business
                {
                    RentalOrderId = _selectedOrderId.Value,
                    ActualReturnDate = dtpActualReturnDate.Value,
                    PaymentMethod = cboReturnPaymentMethod.SelectedItem?.ToString() ?? "Tiền mặt",
                    Note = txtReturnNote.Text,
                    DetailDamages = _details.Select(d => new ReturnDetailDamageDto { DetailId = d.DetailId, DamageFee = d.DamageFee, Note = d.Note }).ToList()
                };
                var res = await _rentalService.ProcessReturnAsync(req); // Chạy Transaction 4 bảng
                if (!res.Success)
                {
                    UiTheme.ApplyErrors(errProvider, res, ("ActualReturnDate", dtpActualReturnDate));
                    UiTheme.Msg(this, res.Message, "Không thể tất toán", MessageBoxIcon.Warning);
                    return;
                }
                txtReturnNote.Clear();
                await LoadActiveOrdersAsync(); // Phiếu vừa trả sẽ tự biến khỏi danh sách chưa trả
                UiTheme.Msg(this, res.Message, "Hoàn tất trả thiết bị");
            }, btnConfirmReturn, btnOrderSearch);
        }

        private async void btnOrderSearch_Click(object? sender, EventArgs e) => await AsyncUiHelper.RunAsync(this, LoadActiveOrdersAsync, btnOrderSearch);
        private async void cboOrderStatusFilter_SelectedIndexChanged(object? sender, EventArgs e) { if (!_isLoading) await AsyncUiHelper.RunAsync(this, LoadActiveOrdersAsync); }
        private async void txtOrderSearch_KeyDown(object? sender, KeyEventArgs e) // Enter để tìm phiếu nhanh
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await AsyncUiHelper.RunAsync(this, LoadActiveOrdersAsync, btnOrderSearch); }
        }
        private void dgvActiveOrders_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) => // Tô màu badge Đang thuê / Quá hạn
            UiTheme.FormatStatusColumn(dgvActiveOrders, e, "colOrderStatus");
    }
}
