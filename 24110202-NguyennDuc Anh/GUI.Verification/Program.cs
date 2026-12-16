using BLL;
using Entity;
using GUI;

internal static class Program
{
    private static int passed;
    private static void Check(bool condition, string name)
    {
        if (!condition) throw new Exception("FAIL: " + name);
        Console.WriteLine("PASS: " + name);
        passed++;
    }

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        VerifyDesignTimeLayout();
        var repository = new MemoryRepository();
        using var form = new TestForm(new NhanVienService(repository)) { ShowInTaskbar = false, Opacity = 0 };
        form.Show();
        Application.DoEvents();
        var grid = form.Find<DataGridView>("dgvNhanVien");
        var id = form.Find<TextBox>("txtMaNV");
        var department = form.Find<ComboBox>("cboPhongBan");
        var add = form.Find<Button>("btnThem");
        var edit = form.Find<Button>("btnSua");
        var delete = form.Find<Button>("btnXoa");
        Check(grid.Rows.Count == 2 && grid.SelectedRows.Count == 0 && grid.CurrentCell is null, "Initial rows and empty selection");
        Check(department.SelectedIndex == -1 && !id.ReadOnly && add.Enabled && !edit.Enabled && !delete.Enabled, "Initial edit state");
        Check(id.Focused, "Initial focus is employee ID");
        var originalSize = form.Size;
        form.Size = form.MinimumSize;
        form.PerformLayout();
        Check(grid.Columns.Cast<DataGridViewColumn>().All(c => c.Width >= TextRenderer.MeasureText(c.HeaderText, grid.ColumnHeadersDefaultCellStyle.Font).Width + 6), "All column headings fit at minimum window size");
        var salaryLabel = form.Controls.OfType<Control>().SelectMany(Descendants).OfType<Label>().Single(l => l.Text == "Lương (VNĐ):");
        Check(salaryLabel.Width >= TextRenderer.MeasureText(salaryLabel.Text, salaryLabel.Font).Width, "Salary label is not clipped");
        form.Size = originalSize;

        grid.CurrentCell = grid.Rows[0].Cells[0];
        grid.ClearSelection();
        grid.Rows[1].Selected = true;
        Check(id.Text == "NV002", "Selected row used even when CurrentRow differs");
        Check(id.ReadOnly && !add.Enabled && edit.Enabled && delete.Enabled && (department.SelectedItem as PhongBan)?.MaPB == "HC", "Selection locks ID and uses department key");

        form.Find<Button>("btnMoi").PerformClick();
        Check(id.Text == "" && !id.ReadOnly && grid.SelectedRows.Count == 0 && department.SelectedIndex == -1 && add.Enabled && !edit.Enabled && !delete.Enabled, "New resets selection, department and buttons");
        form.SendDialogKey(Keys.Enter);
        Check(form.Messages.Last().Error && repository.Writes == 0, "Enter validates empty input");
        id.Text = " NV003 ";
        form.Find<TextBox>("txtHoTen").Text = "Nhân viên mới";
        department.SelectedItem = department.Items.Cast<PhongBan>().Single(p => p.MaPB == "KT");
        form.Find<TextBox>("txtLuong").Text = "8500000,50";
        form.SendDialogKey(Keys.Enter);
        Check(repository.Writes == 1 && grid.Rows.Count == 3 && !form.Messages.Last().Error && id.Text == "", "Enter adds and reloads after successful save");

        grid.CurrentCell = grid.Rows[2].Cells[0];
        Check(form.Find<TextBox>("txtLuong").Text == "8500000,5", "Salary format remains Vietnamese under en-US OS culture");
        var messageCount = form.Messages.Count;
        repository.FailWrite = true;
        edit.PerformClick();
        Check(form.Messages.Count == messageCount + 1 && form.Messages.Last().Error && id.Text == "NV003", "Failed save preserves input and reports only error");
        repository.FailWrite = false;
        form.ConfirmAnswer = false;
        var before = repository.Writes;
        delete.PerformClick();
        Check(repository.Writes == before && grid.Rows.Count == 3, "Declined delete does not write");
        form.ConfirmAnswer = true;
        delete.PerformClick();
        Check(repository.Writes == before + 1 && grid.Rows.Count == 2 && id.Text == "", "Confirmed delete reloads and resets");

        form.SearchKeyword = "Bình";
        form.Find<Button>("btnTimKiem").PerformClick();
        Check(grid.Rows.Count == 1 && grid.SelectedRows.Count == 0, "Search resets selection");
        form.SearchKeyword = "";
        form.Find<Button>("btnTimKiem").PerformClick();
        Check(grid.Rows.Count == 2, "Empty search shows all employees");

        form.ConfirmAnswer = false;
        var confirmations = form.Confirmations;
        form.SendDialogKey(Keys.Escape);
        Check(!form.IsDisposed && form.Confirmations == confirmations + 1, "Escape asks once and No cancels close");
        confirmations = form.Confirmations;
        form.Close();
        Check(!form.IsDisposed && form.Confirmations == confirmations + 1, "Window close asks once and No cancels");
        form.ConfirmAnswer = true;
        confirmations = form.Confirmations;
        form.Find<Button>("btnThoat").PerformClick();
        Check(form.IsDisposed && form.Confirmations == confirmations + 1, "Exit asks once and Yes closes");
        Console.WriteLine($"Verified {passed} GUI checks.");
    }

    private static IEnumerable<Control> Descendants(Control control)
    {
        yield return control;
        foreach (Control child in control.Controls)
            foreach (var descendant in Descendants(child)) yield return descendant;
    }

    private static void VerifyDesignTimeLayout()
    {
        var previousContext = System.ComponentModel.LicenseManager.CurrentContext;
        try
        {
            System.ComponentModel.LicenseManager.CurrentContext =
                new System.ComponentModel.Design.DesigntimeLicenseContext();
            using var form = new TestForm(new NhanVienService(new MemoryRepository()))
                { ShowInTaskbar = false, Opacity = 0 };
            form.Show();
            Application.DoEvents();
            var buttons = new[] { "btnMoi", "btnThem", "btnSua", "btnXoa", "btnTimKiem", "btnThoat" }
                .Select(form.Find<Button>).ToArray();
            Check(buttons.All(b => b.Visible && b.Height >= 40 && !string.IsNullOrWhiteSpace(b.Text)),
                "Design time: all six buttons have text and full height");
            Check(buttons.Zip(buttons.Skip(1)).All(pair => pair.Second.Top >= pair.First.Bottom),
                "Design time: function buttons do not overlap");
            var grid = form.Find<DataGridView>("dgvNhanVien");
            Check(grid.Columns.Count == 7 && grid.ColumnHeadersVisible &&
                grid.Columns.Cast<DataGridViewColumn>().All(c => !string.IsNullOrWhiteSpace(c.HeaderText)),
                "Design time: all seven column headers are configured");
            Check(grid.DataSource is null && form.Messages.Count == 0,
                "Design time: no runtime data loading or database error dialogs");
            Check(form.Find<DateTimePicker>("dtpNgaySinh").Value.Date == new DateTime(2000, 1, 1),
                "Design time: date defaults to 01/01/2000");
        }
        finally { System.ComponentModel.LicenseManager.CurrentContext = previousContext; }
    }
}

internal sealed class TestForm(NhanVienService service) : MainForm(service)
{
    public List<(string Message, bool Error)> Messages { get; } = new();
    public bool ConfirmAnswer { get; set; }
    public int Confirmations { get; private set; }
    public string? SearchKeyword { get; set; }
    public T Find<T>(string name) where T : Control => (T)Controls.Find(name, true).Single();
    public void SendDialogKey(Keys key) => ProcessDialogKey(key);
    protected override void ShowMessage(string message, bool error) => Messages.Add((message, error));
    protected override bool Confirm(string message, string title) { Confirmations++; return ConfirmAnswer; }
    protected override string? GetSearchKeyword() => SearchKeyword;
}

internal sealed class MemoryRepository : INhanVienRepository
{
    private readonly List<NhanVien> employees = new()
    {
        new() { MaNV = "NV001", HoTen = "An", GioiTinh = true, NgaySinh = new(1990, 5, 15), MaPB = "KT", Luong = 8500000 },
        new() { MaNV = "NV002", HoTen = "Bình", GioiTinh = false, NgaySinh = new(1992, 8, 22), MaPB = "HC", Luong = 7200000 }
    };
    public int Writes;
    public bool FailWrite;
    public void Initialize() { }
    public List<PhongBan> GetDepartments() => new() { new() { MaPB = "KT", TenPB = "Phòng Kế Toán" }, new() { MaPB = "HC", TenPB = "Phòng Hành Chính" } };
    public List<NhanVienRow> GetEmployees(string? keyword = null) => employees
        .Where(n => string.IsNullOrEmpty(keyword) || n.MaNV.Contains(keyword) || n.HoTen.Contains(keyword))
        .Select(n => new NhanVienRow { MaNV = n.MaNV, HoTen = n.HoTen, GioiTinh = n.GioiTinh, NgaySinh = n.NgaySinh,
            DiaChi = n.DiaChi, Luong = n.Luong, MaPB = n.MaPB, TenPB = GetDepartments().Single(p => p.MaPB == n.MaPB).TenPB }).ToList();
    public bool EmployeeExists(string id) => employees.Any(n => n.MaNV == id);
    public bool DepartmentExists(string id) => GetDepartments().Any(p => p.MaPB == id);
    public void Add(NhanVien employee) { Write(); employees.Add(employee); }
    public void Update(NhanVien employee) { Write(); employees[employees.FindIndex(n => n.MaNV == employee.MaNV)] = employee; }
    public void Delete(string id) { Write(); employees.RemoveAll(n => n.MaNV == id); }
    private void Write()
    {
        if (FailWrite) throw new InvalidOperationException("Lỗi lưu mô phỏng");
        Writes++;
    }
}
