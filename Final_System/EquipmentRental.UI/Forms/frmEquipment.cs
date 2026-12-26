// [UI] [DI] [ASYNC] [EVENT] [CN2] Form quản lý Danh mục & Thiết bị cho thuê (CRUD 2 tab + ErrorProvider)
using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.UI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace EquipmentRental.UI.Forms
{
    public partial class frmEquipment : Form
    {
        private readonly IEquipmentService _equipmentService = null!; // Service nghiệp vụ thiết bị [DI]
        private readonly ICategoryService _categoryService = null!; // Service nghiệp vụ danh mục [DI]
        private int? _selectedEqId, _selectedCatId; // ID bản ghi đang chọn để Sửa/Xóa (null = chưa chọn)
        private bool _isLoading; // Cờ chặn SelectionChanged/SelectedIndexChanged chạy đệ quy lúc đang nạp DataSource

        public frmEquipment() => InitializeComponent(); // Constructor rỗng cho WinForms Designer

        [ActivatorUtilitiesConstructor] // Constructor được DI Container gọi [DI]
        public frmEquipment(IEquipmentService equipmentService, ICategoryService categoryService)
        {
            (_equipmentService, _categoryService) = (equipmentService, categoryService);
            InitializeComponent();
            if (!AsyncUiHelper.IsInDesignMode(this))
            {
                UiTheme.InitGrids(dgvEquipments, dgvCategories); // Double-buffer + tắt AutoGenerateColumns
                cboEqStatus.SelectedIndex = 0; // Mặc định trạng thái "Sẵn sàng"
            }
        }

        private async void frmEquipment_Load(object? sender, EventArgs e) // [EVENT] [ASYNC] Tải danh mục và thiết bị lúc mở form
        {
            if (!AsyncUiHelper.IsInDesignMode(this) && _equipmentService != null)
                await AsyncUiHelper.RunAsync(this, LoadAllAsync);
        }

        private async Task LoadAllAsync() { await LoadCategoriesAsync(); await LoadEquipmentsAsync(); } // Tải cả 2 tab đồng bộ

        private async Task LoadCategoriesAsync() // Đổ danh mục vào lưới + 2 ComboBox (tìm kiếm & nhập liệu)
        {
            _isLoading = true;
            try
            {
                var cats = await _categoryService.GetAllAsync();
                dgvCategories.DataSource = cats;
                cboSearchCategory.DisplayMember = cboEqCategory.DisplayMember = nameof(CategoryDto.CategoryName); // Đặt Display/ValueMember trước DataSource
                cboSearchCategory.ValueMember = cboEqCategory.ValueMember = nameof(CategoryDto.CategoryId);
                cboSearchCategory.DataSource = new List<CategoryDto> { new() { CategoryId = 0, CategoryName = "-- Tất cả --" } }.Concat(cats).ToList();
                cboEqCategory.DataSource = cats.ToList(); // Copy list riêng để 2 ComboBox không đồng bộ vị trí chọn nhau
            }
            finally { _isLoading = false; }
        }

        private async Task LoadEquipmentsAsync() => // Đổ danh sách thiết bị (OnlyAvailable = false để hiện cả Bảo trì/Ngưng dùng)
            dgvEquipments.DataSource = await _equipmentService.GetAvailableEquipmentsAsync(new EquipmentFilterDto
            {
                Keyword = txtSearchEquipment.Text,
                CategoryId = cboSearchCategory.SelectedValue is int id && id > 0 ? id : null,
                OnlyAvailable = false
            });

        // --- [EVENT] Chọn dòng trên lưới -> đổ ngược dữ liệu lên các ô nhập ---
        private void dgvEquipments_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvEquipments.CurrentRow?.DataBoundItem is not EquipmentDto x) return;
            errProvider.Clear();
            _selectedEqId = x.EquipmentId;
            txtEqCode.Text = x.Code;
            txtEqName.Text = x.Name;
            cboEqCategory.SelectedValue = x.CategoryId;
            nudEqDailyRate.Value = Math.Clamp(x.DailyRate, 0, nudEqDailyRate.Maximum); // Clamp tránh ArgumentOutOfRangeException
            nudEqDeposit.Value = Math.Clamp(x.DepositAmount, 0, nudEqDeposit.Maximum);
            nudEqTotalQty.Value = Math.Clamp(x.TotalQty, 0, nudEqTotalQty.Maximum);
            nudEqAvailableQty.Value = Math.Clamp(x.AvailableQty, 0, nudEqAvailableQty.Maximum);
            cboEqStatus.SelectedItem = x.Status;
        }

        private void dgvCategories_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvCategories.CurrentRow?.DataBoundItem is not CategoryDto x) return;
            errProvider.Clear();
            _selectedCatId = x.CategoryId;
            txtCatName.Text = x.CategoryName;
            txtCatDescription.Text = x.Description ?? "";
        }

        // --- Xóa trắng form nhập để thêm mới ---
        private void ClearEquipmentForm()
        {
            errProvider.Clear();
            _selectedEqId = null;
            txtEqCode.Clear(); txtEqName.Clear();
            if (cboEqCategory.Items.Count > 0) cboEqCategory.SelectedIndex = 0;
            nudEqDailyRate.Value = nudEqDeposit.Value = 0;
            nudEqTotalQty.Value = nudEqAvailableQty.Value = 1;
            cboEqStatus.SelectedIndex = 0;
            txtEqCode.Focus();
        }

        private void ClearCategoryForm()
        {
            errProvider.Clear();
            _selectedCatId = null;
            txtCatName.Clear(); txtCatDescription.Clear();
            txtCatName.Focus();
        }

        private EquipmentDto ReadEqForm(int id) => new() // Gom dữ liệu từ control -> EquipmentDto
        {
            EquipmentId = id,
            CategoryId = cboEqCategory.SelectedValue is int cid ? cid : 0,
            Code = txtEqCode.Text,
            Name = txtEqName.Text,
            DailyRate = nudEqDailyRate.Value,
            DepositAmount = nudEqDeposit.Value,
            TotalQty = (int)nudEqTotalQty.Value,
            AvailableQty = (int)nudEqAvailableQty.Value,
            Status = cboEqStatus.SelectedItem?.ToString() ?? "Sẵn sàng"
        };

        // --- Helper dùng chung cho cả 6 nút CRUD (Thiết bị & Danh mục) tránh lặp try/RunAsync/ErrorProvider ---
        private Task RunCrudAsync(Func<Task<ServiceResult>> op, bool isEq, bool clearOnOk, string failTitle)
        {
            Button[] btns = isEq ? [btnEqAdd, btnEqUpdate, btnEqDelete] : [btnCatAdd, btnCatUpdate, btnCatDelete]; // Khóa đúng nhóm nút của tab đang thao tác
            return AsyncUiHelper.RunAsync(this, async () =>
            {
                var res = await op(); // Gọi Service thực thi async
                if (!res.Success) // Lỗi nghiệp vụ -> gắn ErrorProvider + hiện cảnh báo
                {
                    if (isEq)
                        UiTheme.ApplyErrors(errProvider, res, ("Code", txtEqCode), ("Name", txtEqName), ("CategoryId", cboEqCategory),
                            ("DailyRate", nudEqDailyRate), ("DepositAmount", nudEqDeposit), ("TotalQty", nudEqTotalQty),
                            ("AvailableQty", nudEqAvailableQty), ("Status", cboEqStatus));
                    else
                        UiTheme.ApplyErrors(errProvider, res, ("CategoryName", txtCatName));
                    UiTheme.Msg(this, res.Message, failTitle, MessageBoxIcon.Warning);
                    return;
                }
                await LoadAllAsync(); // Thành công -> nạp lại cả 2 lưới (cập nhật EquipmentCount bên tab Danh mục)
                if (clearOnOk) { if (isEq) ClearEquipmentForm(); else ClearCategoryForm(); } // Reset ô nhập nếu Thêm/Xóa
                UiTheme.Msg(this, res.Message, "Thành công");
            }, btns);
        }

        // --- [EVENT] CRUD Thiết bị ---
        private async void btnEqAdd_Click(object? sender, EventArgs e) =>
            await RunCrudAsync(async () => await _equipmentService.CreateAsync(ReadEqForm(0)), true, true, "Kiểm tra dữ liệu");

        private async void btnEqUpdate_Click(object? sender, EventArgs e)
        {
            if (!_selectedEqId.HasValue) { UiTheme.Msg(this, "Vui lòng chọn thiết bị trong danh sách để cập nhật.", "Thông báo"); return; }
            await RunCrudAsync(async () => await _equipmentService.UpdateAsync(ReadEqForm(_selectedEqId.Value)), true, false, "Kiểm tra dữ liệu");
        }

        private async void btnEqDelete_Click(object? sender, EventArgs e)
        {
            if (!_selectedEqId.HasValue) { UiTheme.Msg(this, "Vui lòng chọn thiết bị cần xóa.", "Thông báo"); return; }
            if (!UiTheme.Confirm(this, $"Bạn có chắc chắn muốn xóa thiết bị '{txtEqName.Text}'?", "Xác nhận xóa")) return;
            await RunCrudAsync(() => _equipmentService.DeleteAsync(_selectedEqId.Value), true, true, "Không thể xóa");
        }

        private void btnEqClear_Click(object? sender, EventArgs e) => ClearEquipmentForm();
        private async void btnSearchEquipment_Click(object? sender, EventArgs e) => await AsyncUiHelper.RunAsync(this, LoadEquipmentsAsync, btnSearchEquipment);
        private async void cboSearchCategory_SelectedIndexChanged(object? sender, EventArgs e) { if (!_isLoading) await AsyncUiHelper.RunAsync(this, LoadEquipmentsAsync); }
        private async void txtSearchEquipment_KeyDown(object? sender, KeyEventArgs e) // Nhấn Enter để tìm nhanh
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await AsyncUiHelper.RunAsync(this, LoadEquipmentsAsync, btnSearchEquipment); }
        }
        private void dgvEquipments_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) => // Tô màu badge trạng thái thiết bị
            UiTheme.FormatStatusColumn(dgvEquipments, e, "colEqStatus");

        // --- [EVENT] CRUD Danh mục ---
        private async void btnCatAdd_Click(object? sender, EventArgs e) =>
            await RunCrudAsync(async () => await _categoryService.CreateAsync(new CategoryDto { CategoryName = txtCatName.Text, Description = txtCatDescription.Text }), false, true, "Kiểm tra dữ liệu");

        private async void btnCatUpdate_Click(object? sender, EventArgs e)
        {
            if (!_selectedCatId.HasValue) { UiTheme.Msg(this, "Vui lòng chọn danh mục cần cập nhật.", "Thông báo"); return; }
            await RunCrudAsync(async () => await _categoryService.UpdateAsync(new CategoryDto { CategoryId = _selectedCatId.Value, CategoryName = txtCatName.Text, Description = txtCatDescription.Text }), false, false, "Kiểm tra dữ liệu");
        }

        private async void btnCatDelete_Click(object? sender, EventArgs e)
        {
            if (!_selectedCatId.HasValue) { UiTheme.Msg(this, "Vui lòng chọn danh mục cần xóa.", "Thông báo"); return; }
            if (!UiTheme.Confirm(this, $"Bạn có chắc chắn muốn xóa danh mục '{txtCatName.Text}'?", "Xác nhận xóa")) return;
            await RunCrudAsync(() => _categoryService.DeleteAsync(_selectedCatId.Value), false, true, "Không thể xóa");
        }

        private void btnCatClear_Click(object? sender, EventArgs e) => ClearCategoryForm();
    }
}
