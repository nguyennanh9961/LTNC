using BLL;
using Entity;
using System.Globalization;

namespace GUI;

public partial class MainForm : Form
{
    private readonly NhanVienService service;
    private string? selectedId;
    private bool binding;
    private bool ready;

    public MainForm() : this(new NhanVienService()) { }

    public MainForm(NhanVienService service)
    {
        this.service = service;
        InitializeComponent();
        if (System.ComponentModel.LicenseManager.UsageMode ==
            System.ComponentModel.LicenseUsageMode.Designtime)
            return;
        AcceptButton = btnThem;
        CancelButton = btnThoat;
        // Để Form hiện trước khi có thể mở hộp thoại lỗi kết nối.
        Load += (sender, e) => BeginInvoke(new Action(() => FormLoaded(sender, e)));
        FormClosing += ConfirmClose;// X & Esc 
        dgvNhanVien.SelectionChanged += SelectEmployee;
        btnMoi.Click += (_, _) => NewEmployee();
        btnThem.Click += (_, _) => SaveEmployee(false);
        btnSua.Click += (_, _) => SaveEmployee(true);
        btnXoa.Click += (_, _) => DeleteEmployee();
        btnTimKiem.Click += (_, _) => SearchEmployees();
        btnThoat.Click += (_, _) => Close();
        NewEmployee();
    }

    private void FormLoaded(object? sender, EventArgs e)
    {
        try
        {
            service.Initialize();
            cboPhongBan.DisplayMember = nameof(PhongBan.TenPB);
            cboPhongBan.ValueMember = nameof(PhongBan.MaPB);
            cboPhongBan.Items.Clear();
            cboPhongBan.Items.AddRange(service.GetDepartments().Cast<object>().ToArray());
            LoadEmployees();
            ready = true;
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Chưa kết nối MySQL — kiểm tra App.config, sau đó dùng Tìm kiếm để nạp lại.";
            ShowError(ex);
        }
        NewEmployee();
    }

    private void LoadEmployees(string? keyword = null)
    {
        var employees = service.GetEmployees(keyword);
        binding = true;
        try
        {
            dgvNhanVien.DataSource = employees;
            dgvNhanVien.ClearSelection();
            dgvNhanVien.CurrentCell = null;
        }
        finally { binding = false; }
        lblStatus.Text = $"{employees.Count} nhân viên  •  " +
            (string.IsNullOrWhiteSpace(keyword) ? "Tất cả phòng ban" : $"Kết quả tìm: {keyword}");
    }

    private void NewEmployee()//New 
    {
        binding = true;
        selectedId = null;
        txtMaNV.Clear(); txtHoTen.Clear(); txtDiaChi.Clear(); txtLuong.Clear();
        txtMaNV.ReadOnly = false;
        cboPhongBan.SelectedIndex = -1;
        rdoNam.Checked = true;
        dtpNgaySinh.Value = new DateTime(2000, 1, 1);
        dgvNhanVien.ClearSelection();
        dgvNhanVien.CurrentCell = null;
        btnThem.Enabled = ready;
        btnSua.Enabled = btnXoa.Enabled = false;
        binding = false;
        txtMaNV.Focus();
        ActiveControl = txtMaNV;
    }

    private void SelectEmployee(object? sender, EventArgs e)//Select 
    {
        if (binding || dgvNhanVien.SelectedRows.Count == 0 ||
            dgvNhanVien.SelectedRows[0].DataBoundItem is not NhanVienRow employee) return;
        selectedId = employee.MaNV;
        txtMaNV.Text = employee.MaNV;
        txtMaNV.ReadOnly = true;
        txtHoTen.Text = employee.HoTen;
        rdoNam.Checked = employee.GioiTinh;
        rdoNu.Checked = !employee.GioiTinh;
        dtpNgaySinh.Value = employee.NgaySinh;
        txtDiaChi.Text = employee.DiaChi;
        txtLuong.Text = employee.Luong.ToString("0.##", CultureInfo.GetCultureInfo("vi-VN"));
        cboPhongBan.SelectedItem = cboPhongBan.Items.Cast<PhongBan>().FirstOrDefault(p => p.MaPB == employee.MaPB);
        btnThem.Enabled = false;
        btnSua.Enabled = btnXoa.Enabled = true;
    }

    private NhanVienInput ReadInput() => new(txtMaNV.Text, txtHoTen.Text, rdoNam.Checked,
        dtpNgaySinh.Value, txtDiaChi.Text, txtLuong.Text, (cboPhongBan.SelectedItem as PhongBan)?.MaPB);

    private void SaveEmployee(bool update)
    {
        try
        {
            if (update)
            {
                if (selectedId is null) return;
                service.Update(selectedId, ReadInput());
            }
            else service.Add(ReadInput());//ReadInput() đọc các ô trên Form, service.Add() chuyển dữ liệu xuống BLL
        }
        catch (Exception ex) { ShowError(ex); return; }
        RefreshAfterSave(update ? "Đã cập nhật nhân viên." : "Đã thêm nhân viên.");
    }

    private void RefreshAfterSave(string message)
    {
        try { LoadEmployees(); NewEmployee(); }
        catch (Exception ex)
        {
            NewEmployee();
            ShowError(new Exception(message + " Tuy nhiên chưa nạp lại được danh sách: " + ex.Message, ex));
            return;
        }
        ShowMessage(message, false);
    }

    private void DeleteEmployee()
    {
        if (selectedId is null) return;
        if (!Confirm($"Xóa nhân viên {selectedId} – {txtHoTen.Text}?", "Xác nhận xóa")) return;
        try { service.Delete(selectedId); }
        catch (Exception ex) { ShowError(ex); return; }
        RefreshAfterSave("Đã xóa nhân viên.");
    }

    private void SearchEmployees()
    {
        var keyword = GetSearchKeyword();
        if (keyword is null) return;
        try
        {
            // Cho phép thử nạp lại sau khi người dùng sửa kết nối/dịch vụ MySQL.
            if (!ready)
            {
                service.Initialize();
                cboPhongBan.DisplayMember = nameof(PhongBan.TenPB);
                cboPhongBan.ValueMember = nameof(PhongBan.MaPB);
                cboPhongBan.Items.Clear();
                cboPhongBan.Items.AddRange(service.GetDepartments().Cast<object>().ToArray());
                ready = true;
            }
            LoadEmployees(keyword);
            NewEmployee();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void ShowError(Exception ex) => ShowMessage(ex.Message, true);

    protected virtual void ShowMessage(string message, bool error) => MessageBox.Show(this, message,
        error ? "Không thực hiện được" : "Thành công", MessageBoxButtons.OK,
        error ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

    protected virtual bool Confirm(string message, string title) => MessageBox.Show(this, message, title,
        MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    protected virtual string? GetSearchKeyword()
    {
        using var dialog = new SearchForm();
        return dialog.ShowDialog(this) == DialogResult.OK ? dialog.Keyword : null;
    }

    private void ConfirmClose(object? sender, FormClosingEventArgs e)
    {
        e.Cancel = !Confirm("Bạn có chắc muốn thoát chương trình?", "Xác nhận thoát");
    }

    private void MainForm_Load(object sender, EventArgs e)
    {

    }
}

internal sealed class SearchForm : Form
{
    private readonly TextBox keyword = new() { Location = new(22, 64), Width = 440, TabIndex = 0 };
    public string Keyword => keyword.Text.Trim();
    public SearchForm()
    {
        Text = "Tìm kiếm nhân viên";
        Font = new Font("Segoe UI", 10);
        ClientSize = new Size(490, 164);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;
        Controls.Add(new Label { Text = "Nhập mã, họ tên hoặc tên phòng ban (để trống: xem tất cả):", AutoSize = true, Location = new(20, 24) });
        Controls.Add(keyword);
        var search = new Button { Text = "Tìm kiếm", Location = new(238, 112), Size = new(108, 32), DialogResult = DialogResult.OK, TabIndex = 1 };
        var cancel = new Button { Text = "Hủy", Location = new(356, 112), Size = new(108, 32), DialogResult = DialogResult.Cancel, TabIndex = 2 };
        Controls.AddRange(new Control[] { search, cancel });
        AcceptButton = search;
        CancelButton = cancel;
    }
}
