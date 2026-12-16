using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.UI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace EquipmentRental.UI.Forms
{
    public partial class frmEquipment : Form
    {
        private readonly IEquipmentService _equipmentService = null!;
        private readonly ICategoryService _categoryService = null!;

        private int? _selectedEquipmentId;
        private int? _selectedCategoryId;
        private bool _isLoading;

        public frmEquipment()
        {
            InitializeComponent();
        }

        [ActivatorUtilitiesConstructor]
        public frmEquipment(IEquipmentService equipmentService, ICategoryService categoryService)
        {
            _equipmentService = equipmentService;
            _categoryService = categoryService;

            InitializeComponent();

            if (!AsyncUiHelper.IsInDesignMode(this))
            {
                UiTheme.EnableDoubleBuffering(dgvEquipments);
                UiTheme.EnableDoubleBuffering(dgvCategories);
                dgvEquipments.AutoGenerateColumns = false;
                dgvCategories.AutoGenerateColumns = false;
                cboEqStatus.SelectedIndex = 0;
            }
        }

        private async void frmEquipment_Load(object? sender, EventArgs e)
        {
            if (AsyncUiHelper.IsInDesignMode(this) || _equipmentService == null) return;
            await AsyncUiHelper.RunAsync(this, LoadAllDataAsync);
        }

        private async Task LoadAllDataAsync()
        {
            await LoadCategoriesAsync();
            await LoadEquipmentsAsync();
        }

        private async Task LoadCategoriesAsync()
        {
            _isLoading = true;
            try
            {
                List<CategoryDto> categories = await _categoryService.GetAllAsync();
                dgvCategories.DataSource = categories;

                var searchList = new List<CategoryDto> { new() { CategoryId = 0, CategoryName = "-- Tất cả --" } };
                searchList.AddRange(categories);
                cboSearchCategory.DataSource = searchList;
                cboSearchCategory.DisplayMember = nameof(CategoryDto.CategoryName);
                cboSearchCategory.ValueMember = nameof(CategoryDto.CategoryId);

                cboEqCategory.DataSource = categories.ToList();
                cboEqCategory.DisplayMember = nameof(CategoryDto.CategoryName);
                cboEqCategory.ValueMember = nameof(CategoryDto.CategoryId);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private async Task LoadEquipmentsAsync()
        {
            int? categoryId = cboSearchCategory.SelectedValue is int id && id > 0 ? id : null;
            var filter = new EquipmentFilterDto
            {
                Keyword = txtSearchEquipment.Text,
                CategoryId = categoryId,
                OnlyAvailable = false
            };

            List<EquipmentDto> items = await _equipmentService.GetAvailableEquipmentsAsync(filter);
            dgvEquipments.DataSource = items;
        }

        private void dgvEquipments_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvEquipments.CurrentRow?.DataBoundItem is not EquipmentDto item) return;

            errProvider.Clear();
            _selectedEquipmentId = item.EquipmentId;
            txtEqCode.Text = item.Code;
            txtEqName.Text = item.Name;
            cboEqCategory.SelectedValue = item.CategoryId;
            nudEqDailyRate.Value = Math.Min(nudEqDailyRate.Maximum, Math.Max(0, item.DailyRate));
            nudEqDeposit.Value = Math.Min(nudEqDeposit.Maximum, Math.Max(0, item.DepositAmount));
            nudEqTotalQty.Value = Math.Min(nudEqTotalQty.Maximum, Math.Max(0, item.TotalQty));
            nudEqAvailableQty.Value = Math.Min(nudEqAvailableQty.Maximum, Math.Max(0, item.AvailableQty));
            cboEqStatus.SelectedItem = item.Status;
        }

        private void dgvCategories_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvCategories.CurrentRow?.DataBoundItem is not CategoryDto item) return;

            errProvider.Clear();
            _selectedCategoryId = item.CategoryId;
            txtCatName.Text = item.CategoryName;
            txtCatDescription.Text = item.Description ?? string.Empty;
        }

        private void ClearEquipmentForm()
        {
            errProvider.Clear();
            _selectedEquipmentId = null;
            txtEqCode.Clear();
            txtEqName.Clear();
            if (cboEqCategory.Items.Count > 0) cboEqCategory.SelectedIndex = 0;
            nudEqDailyRate.Value = 0;
            nudEqDeposit.Value = 0;
            nudEqTotalQty.Value = 1;
            nudEqAvailableQty.Value = 1;
            cboEqStatus.SelectedIndex = 0;
            txtEqCode.Focus();
        }

        private void ClearCategoryForm()
        {
            errProvider.Clear();
            _selectedCategoryId = null;
            txtCatName.Clear();
            txtCatDescription.Clear();
            txtCatName.Focus();
        }

        private EquipmentDto ReadEquipmentForm()
        {
            return new EquipmentDto
            {
                EquipmentId = _selectedEquipmentId ?? 0,
                CategoryId = cboEqCategory.SelectedValue is int id ? id : 0,
                Code = txtEqCode.Text,
                Name = txtEqName.Text,
                DailyRate = nudEqDailyRate.Value,
                DepositAmount = nudEqDeposit.Value,
                TotalQty = (int)nudEqTotalQty.Value,
                AvailableQty = (int)nudEqAvailableQty.Value,
                Status = cboEqStatus.SelectedItem?.ToString() ?? "Sẵn sàng"
            };
        }

        private void ApplyEquipmentErrors(ServiceResult result)
        {
            errProvider.Clear();
            if (result.FieldErrors.TryGetValue("Code", out string? codeErr)) errProvider.SetError(txtEqCode, codeErr);
            if (result.FieldErrors.TryGetValue("Name", out string? nameErr)) errProvider.SetError(txtEqName, nameErr);
            if (result.FieldErrors.TryGetValue("CategoryId", out string? catErr)) errProvider.SetError(cboEqCategory, catErr);
            if (result.FieldErrors.TryGetValue("DailyRate", out string? rateErr)) errProvider.SetError(nudEqDailyRate, rateErr);
            if (result.FieldErrors.TryGetValue("DepositAmount", out string? depErr)) errProvider.SetError(nudEqDeposit, depErr);
            if (result.FieldErrors.TryGetValue("TotalQty", out string? totErr)) errProvider.SetError(nudEqTotalQty, totErr);
            if (result.FieldErrors.TryGetValue("AvailableQty", out string? avErr)) errProvider.SetError(nudEqAvailableQty, avErr);
            if (result.FieldErrors.TryGetValue("Status", out string? stErr)) errProvider.SetError(cboEqStatus, stErr);
        }

        private async void btnEqAdd_Click(object? sender, EventArgs e)
        {
            await AsyncUiHelper.RunAsync(this, async () =>
            {
                EquipmentDto dto = ReadEquipmentForm();
                dto.EquipmentId = 0;
                ServiceResult<EquipmentDto> result = await _equipmentService.CreateAsync(dto);
                if (!result.Success)
                {
                    ApplyEquipmentErrors(result);
                    MessageBox.Show(this, result.Message, "Kiểm tra dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await LoadAllDataAsync();
                ClearEquipmentForm();
                MessageBox.Show(this, result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }, btnEqAdd, btnEqUpdate, btnEqDelete);
        }

        private async void btnEqUpdate_Click(object? sender, EventArgs e)
        {
            if (!_selectedEquipmentId.HasValue)
            {
                MessageBox.Show(this, "Vui lòng chọn thiết bị trong danh sách để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await AsyncUiHelper.RunAsync(this, async () =>
            {
                EquipmentDto dto = ReadEquipmentForm();
                ServiceResult<EquipmentDto> result = await _equipmentService.UpdateAsync(dto);
                if (!result.Success)
                {
                    ApplyEquipmentErrors(result);
                    MessageBox.Show(this, result.Message, "Kiểm tra dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await LoadAllDataAsync();
                MessageBox.Show(this, result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }, btnEqAdd, btnEqUpdate, btnEqDelete);
        }

        private async void btnEqDelete_Click(object? sender, EventArgs e)
        {
            if (!_selectedEquipmentId.HasValue)
            {
                MessageBox.Show(this, "Vui lòng chọn thiết bị cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(
                    this,
                    $"Bạn có chắc chắn muốn xóa thiết bị '{txtEqName.Text}'?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            await AsyncUiHelper.RunAsync(this, async () =>
            {
                ServiceResult result = await _equipmentService.DeleteAsync(_selectedEquipmentId.Value);
                if (!result.Success)
                {
                    MessageBox.Show(this, result.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await LoadAllDataAsync();
                ClearEquipmentForm();
                MessageBox.Show(this, result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }, btnEqAdd, btnEqUpdate, btnEqDelete);
        }

        private void btnEqClear_Click(object? sender, EventArgs e) => ClearEquipmentForm();

        private async void btnSearchEquipment_Click(object? sender, EventArgs e)
        {
            await AsyncUiHelper.RunAsync(this, LoadEquipmentsAsync, btnSearchEquipment);
        }

        private async void cboSearchCategory_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoading) return;
            await AsyncUiHelper.RunAsync(this, LoadEquipmentsAsync);
        }

        private async void txtSearchEquipment_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await AsyncUiHelper.RunAsync(this, LoadEquipmentsAsync, btnSearchEquipment);
            }
        }

        private void dgvEquipments_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvEquipments.Columns[e.ColumnIndex].Name == "colEqStatus" && e.Value != null)
            {
                UiTheme.ApplyStatusBadgeStyle(e.CellStyle!, e.Value.ToString());
            }
        }

        private async void btnCatAdd_Click(object? sender, EventArgs e)
        {
            await AsyncUiHelper.RunAsync(this, async () =>
            {
                errProvider.Clear();
                var dto = new CategoryDto
                {
                    CategoryName = txtCatName.Text,
                    Description = txtCatDescription.Text
                };

                ServiceResult<CategoryDto> result = await _categoryService.CreateAsync(dto);
                if (!result.Success)
                {
                    if (result.FieldErrors.TryGetValue("CategoryName", out string? err))
                    {
                        errProvider.SetError(txtCatName, err);
                    }
                    MessageBox.Show(this, result.Message, "Kiểm tra dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await LoadAllDataAsync();
                ClearCategoryForm();
                MessageBox.Show(this, result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }, btnCatAdd, btnCatUpdate, btnCatDelete);
        }

        private async void btnCatUpdate_Click(object? sender, EventArgs e)
        {
            if (!_selectedCategoryId.HasValue)
            {
                MessageBox.Show(this, "Vui lòng chọn danh mục cần cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await AsyncUiHelper.RunAsync(this, async () =>
            {
                errProvider.Clear();
                var dto = new CategoryDto
                {
                    CategoryId = _selectedCategoryId.Value,
                    CategoryName = txtCatName.Text,
                    Description = txtCatDescription.Text
                };

                ServiceResult<CategoryDto> result = await _categoryService.UpdateAsync(dto);
                if (!result.Success)
                {
                    if (result.FieldErrors.TryGetValue("CategoryName", out string? err))
                    {
                        errProvider.SetError(txtCatName, err);
                    }
                    MessageBox.Show(this, result.Message, "Kiểm tra dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await LoadAllDataAsync();
                MessageBox.Show(this, result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }, btnCatAdd, btnCatUpdate, btnCatDelete);
        }

        private async void btnCatDelete_Click(object? sender, EventArgs e)
        {
            if (!_selectedCategoryId.HasValue)
            {
                MessageBox.Show(this, "Vui lòng chọn danh mục cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(
                    this,
                    $"Bạn có chắc chắn muốn xóa danh mục '{txtCatName.Text}'?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            await AsyncUiHelper.RunAsync(this, async () =>
            {
                ServiceResult result = await _categoryService.DeleteAsync(_selectedCategoryId.Value);
                if (!result.Success)
                {
                    MessageBox.Show(this, result.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await LoadAllDataAsync();
                ClearCategoryForm();
                MessageBox.Show(this, result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }, btnCatAdd, btnCatUpdate, btnCatDelete);
        }

        private void btnCatClear_Click(object? sender, EventArgs e) => ClearCategoryForm();
    }
}
