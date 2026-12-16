using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.UI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace EquipmentRental.UI.Forms
{
    public partial class frmCustomer : Form
    {
        private readonly ICustomerService _customerService = null!;

        private int? _selectedCustomerId;
        private bool _isLoading;

        public frmCustomer()
        {
            InitializeComponent();
        }

        [ActivatorUtilitiesConstructor]
        public frmCustomer(ICustomerService customerService)
        {
            _customerService = customerService;
            InitializeComponent();

            if (!AsyncUiHelper.IsInDesignMode(this))
            {
                UiTheme.EnableDoubleBuffering(dgvCustomers);
                UiTheme.EnableDoubleBuffering(dgvRentalHistory);
                dgvCustomers.AutoGenerateColumns = false;
                dgvRentalHistory.AutoGenerateColumns = false;
            }
        }

        private async void frmCustomer_Load(object? sender, EventArgs e)
        {
            if (AsyncUiHelper.IsInDesignMode(this) || _customerService == null) return;
            await AsyncUiHelper.RunAsync(this, LoadCustomersAsync);
        }

        private async Task LoadCustomersAsync()
        {
            _isLoading = true;
            try
            {
                List<CustomerDto> customers = await _customerService.GetAllAsync(txtSearchCustomer.Text);
                dgvCustomers.DataSource = customers;
                lblCusGridTitle.Text = $"Danh sách Khách hàng ({customers.Count})";
            }
            finally
            {
                _isLoading = false;
            }

            if (dgvCustomers.CurrentRow?.DataBoundItem is CustomerDto selected)
            {
                PopulateEditor(selected);
                await LoadHistoryAsync(selected);
            }
            else
            {
                dgvRentalHistory.DataSource = Array.Empty<CustomerRentalHistoryDto>();
                lblHistoryHeader.Text = "Lịch sử thuê thiết bị của khách hàng";
            }
        }

        private void PopulateEditor(CustomerDto customer)
        {
            errProvider.Clear();
            _selectedCustomerId = customer.CustomerId;
            txtFullName.Text = customer.FullName;
            txtPhone.Text = customer.Phone;
            txtIdentityCard.Text = customer.IdentityCard;
            txtAddress.Text = customer.Address ?? string.Empty;
        }

        private async Task LoadHistoryAsync(CustomerDto customer)
        {
            List<CustomerRentalHistoryDto> history = await _customerService.GetCustomerRentalHistoryAsync(customer.CustomerId);
            dgvRentalHistory.DataSource = history;
            lblHistoryHeader.Text = $"Lịch sử thuê thiết bị của '{customer.FullName}' ({history.Count} phiếu thuê)";
        }

        private async void dgvCustomers_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvCustomers.CurrentRow?.DataBoundItem is not CustomerDto selected) return;
            PopulateEditor(selected);
            await AsyncUiHelper.RunAsync(this, () => LoadHistoryAsync(selected));
        }

        private void ClearCustomerForm()
        {
            errProvider.Clear();
            _selectedCustomerId = null;
            txtFullName.Clear();
            txtPhone.Clear();
            txtIdentityCard.Clear();
            txtAddress.Clear();
            txtFullName.Focus();
        }

        private CustomerDto ReadCustomerForm()
        {
            return new CustomerDto
            {
                CustomerId = _selectedCustomerId ?? 0,
                FullName = txtFullName.Text,
                Phone = txtPhone.Text,
                IdentityCard = txtIdentityCard.Text,
                Address = txtAddress.Text
            };
        }

        private void ApplyFieldErrors(ServiceResult result)
        {
            errProvider.Clear();
            if (result.FieldErrors.TryGetValue("FullName", out string? nameErr)) errProvider.SetError(txtFullName, nameErr);
            if (result.FieldErrors.TryGetValue("Phone", out string? phoneErr)) errProvider.SetError(txtPhone, phoneErr);
            if (result.FieldErrors.TryGetValue("IdentityCard", out string? cccdErr)) errProvider.SetError(txtIdentityCard, cccdErr);
        }

        private async void btnCusAdd_Click(object? sender, EventArgs e)
        {
            await AsyncUiHelper.RunAsync(this, async () =>
            {
                CustomerDto dto = ReadCustomerForm();
                dto.CustomerId = 0;
                ServiceResult<CustomerDto> result = await _customerService.CreateAsync(dto);
                if (!result.Success)
                {
                    ApplyFieldErrors(result);
                    MessageBox.Show(this, result.Message, "Kiểm tra dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await LoadCustomersAsync();
                ClearCustomerForm();
                MessageBox.Show(this, result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }, btnCusAdd, btnCusUpdate, btnCusDelete);
        }

        private async void btnCusUpdate_Click(object? sender, EventArgs e)
        {
            if (!_selectedCustomerId.HasValue)
            {
                MessageBox.Show(this, "Vui lòng chọn khách hàng cần cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await AsyncUiHelper.RunAsync(this, async () =>
            {
                CustomerDto dto = ReadCustomerForm();
                ServiceResult<CustomerDto> result = await _customerService.UpdateAsync(dto);
                if (!result.Success)
                {
                    ApplyFieldErrors(result);
                    MessageBox.Show(this, result.Message, "Kiểm tra dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await LoadCustomersAsync();
                MessageBox.Show(this, result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }, btnCusAdd, btnCusUpdate, btnCusDelete);
        }

        private async void btnCusDelete_Click(object? sender, EventArgs e)
        {
            if (!_selectedCustomerId.HasValue)
            {
                MessageBox.Show(this, "Vui lòng chọn khách hàng cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(
                    this,
                    $"Bạn có chắc chắn muốn xóa khách hàng '{txtFullName.Text}'?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            await AsyncUiHelper.RunAsync(this, async () =>
            {
                ServiceResult result = await _customerService.DeleteAsync(_selectedCustomerId.Value);
                if (!result.Success)
                {
                    MessageBox.Show(this, result.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await LoadCustomersAsync();
                ClearCustomerForm();
                MessageBox.Show(this, result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }, btnCusAdd, btnCusUpdate, btnCusDelete);
        }

        private void btnCusClear_Click(object? sender, EventArgs e) => ClearCustomerForm();

        private async void btnSearchCustomer_Click(object? sender, EventArgs e)
        {
            await AsyncUiHelper.RunAsync(this, LoadCustomersAsync, btnSearchCustomer);
        }

        private async void btnClearSearchCustomer_Click(object? sender, EventArgs e)
        {
            txtSearchCustomer.Clear();
            await AsyncUiHelper.RunAsync(this, LoadCustomersAsync, btnSearchCustomer, btnClearSearchCustomer);
        }

        private async void txtSearchCustomer_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await AsyncUiHelper.RunAsync(this, LoadCustomersAsync, btnSearchCustomer);
            }
        }

        private void dgvRentalHistory_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvRentalHistory.Columns[e.ColumnIndex].Name == "colHistoryStatus" && e.Value != null)
            {
                UiTheme.ApplyStatusBadgeStyle(e.CellStyle!, e.Value.ToString());
            }
        }
    }
}
