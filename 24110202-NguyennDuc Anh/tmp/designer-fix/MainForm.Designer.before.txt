#nullable enable
namespace GUI;

partial class MainForm
{
    private System.ComponentModel.IContainer? components;
    private ComboBox cboPhongBan = null!;
    private TextBox txtMaNV = null!, txtHoTen = null!, txtDiaChi = null!, txtLuong = null!;
    private RadioButton rdoNam = null!, rdoNu = null!;
    private DateTimePicker dtpNgaySinh = null!;
    private DataGridView dgvNhanVien = null!;
    private Button btnMoi = null!, btnThem = null!, btnSua = null!, btnXoa = null!, btnTimKiem = null!, btnThoat = null!;
    private Label lblStatus = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        SuspendLayout();
        Text = "Quản lý nhân viên – 24110202 – Nguyễn Đức Anh";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1250, 700);
        MinimumSize = new Size(1150, 680);
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(245, 247, 251);
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24, 12, 24, 14), ColumnCount = 2, RowCount = 4 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 176));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 244));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        Controls.Add(root);

        var title = new Label { Text = "QUẢN LÝ NHÂN VIÊN THEO PHÒNG BAN", Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.FromArgb(27, 63, 103) };
        root.Controls.Add(title, 0, 0); root.SetColumnSpan(title, 2);

        var info = new GroupBox { Text = "Thông tin nhân viên", Dock = DockStyle.Fill, Padding = new Padding(16, 20, 16, 12), TabIndex = 0 };
        root.Controls.Add(info, 0, 1);
        var fields = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 4 };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47));
        for (var i = 0; i < 4; i++) fields.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
        info.Controls.Add(fields);
        cboPhongBan = new ComboBox { Name = "cboPhongBan", DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill, TabIndex = 0, AccessibleName = "Phòng ban" };
        txtMaNV = new TextBox { Name = "txtMaNV", MaxLength = 20, Dock = DockStyle.Fill, TabIndex = 1 };
        txtHoTen = new TextBox { Name = "txtHoTen", MaxLength = 100, Dock = DockStyle.Fill, TabIndex = 2 };
        var gender = new FlowLayoutPanel { Dock = DockStyle.Fill, TabIndex = 3, Margin = new Padding(3, 0, 3, 0) };
        rdoNam = new RadioButton { Text = "Nam", AutoSize = true, Checked = true, TabIndex = 0 };
        rdoNu = new RadioButton { Text = "Nữ", AutoSize = true, TabIndex = 1 };
        gender.Controls.AddRange(new Control[] { rdoNam, rdoNu });
        dtpNgaySinh = new DateTimePicker { Name = "dtpNgaySinh", Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Dock = DockStyle.Fill, TabIndex = 4 };
        txtDiaChi = new TextBox { Name = "txtDiaChi", MaxLength = 200, Dock = DockStyle.Fill, TabIndex = 5 };
        txtLuong = new TextBox { Name = "txtLuong", Dock = DockStyle.Fill, TabIndex = 6, PlaceholderText = "Ví dụ: 8.500.000", MaxLength = 25 };

        AddField(fields, "Phòng ban:", cboPhongBan, 0, 0);
        AddField(fields, "Mã nhân viên:", txtMaNV, 0, 1);
        AddField(fields, "Họ và tên:", txtHoTen, 0, 2);
        AddField(fields, "Giới tính:", gender, 0, 3);
        AddField(fields, "Ngày sinh:", dtpNgaySinh, 2, 0);
        AddField(fields, "Địa chỉ:", txtDiaChi, 2, 1);
        AddField(fields, "Lương (VNĐ):", txtLuong, 2, 2);

        var functions = new GroupBox { Text = "Chức năng", Dock = DockStyle.Fill, Padding = new Padding(12, 20, 12, 12), TabIndex = 1, Margin = new Padding(14, 3, 3, 3) };
        root.Controls.Add(functions, 1, 1); root.SetRowSpan(functions, 2);
        var buttons = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1, RowCount = 6 };
        buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        functions.Controls.Add(buttons);
        btnMoi = MakeButton("Mới", "▣", 0);
        btnThem = MakeButton("Thêm", "+", 1);
        btnSua = MakeButton("Sửa", "✎", 2);
        btnXoa = MakeButton("Xóa", "×", 3);
        btnTimKiem = MakeButton("Tìm kiếm", "⌕", 4);
        btnThoat = MakeButton("Thoát", "⏻", 5);
        foreach (var button in new[] { btnMoi, btnThem, btnSua, btnXoa, btnTimKiem, btnThoat }) buttons.Controls.Add(button);

        var list = new GroupBox { Text = "Danh sách nhân viên", Dock = DockStyle.Fill, Padding = new Padding(10, 22, 10, 10), TabIndex = 2, Margin = new Padding(3, 14, 3, 3) };
        root.Controls.Add(list, 0, 2);
        dgvNhanVien = new DataGridView { Name = "dgvNhanVien", Dock = DockStyle.Fill, AutoGenerateColumns = false,
            ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
            MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersWidth = 28,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, EnableHeadersVisualStyles = false,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells, TabIndex = 0 };
        dgvNhanVien.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(35, 73, 113), ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), Padding = new Padding(0, 8, 0, 8) };
        dgvNhanVien.DefaultCellStyle = new DataGridViewCellStyle { Padding = new Padding(3, 6, 3, 6), SelectionBackColor = Color.FromArgb(216, 231, 248), SelectionForeColor = Color.FromArgb(20, 40, 60) };
        dgvNhanVien.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 246, 251);
        dgvNhanVien.Columns.Add(Column("MaNV", "Mã NV", 65, 65));
        dgvNhanVien.Columns.Add(Column("HoTen", "Họ và tên", 150, 130));
        dgvNhanVien.Columns.Add(Column("GioiTinhText", "Giới tính", 90, 85));
        dgvNhanVien.Columns.Add(Column("NgaySinh", "Ngày sinh", 95, 90, "dd/MM/yyyy"));
        var address = Column("DiaChi", "Địa chỉ", 210, 140); address.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        dgvNhanVien.Columns.Add(address);
        var salary = Column("Luong", "Lương", 100, 95, "#,##0.##"); salary.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dgvNhanVien.Columns.Add(salary);
        dgvNhanVien.Columns.Add(Column("TenPB", "Phòng ban", 145, 130));
        list.Controls.Add(dgvNhanVien);
        lblStatus = new Label { Text = "Đang nạp dữ liệu…", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft, ForeColor = Color.FromArgb(90, 105, 120), Font = new Font("Segoe UI", 9) };
        root.Controls.Add(lblStatus, 0, 3); root.SetColumnSpan(lblStatus, 2);
        ResumeLayout(true);
    }

    private static void AddField(TableLayoutPanel panel, string text, Control control, int column, int row)
    {
        panel.Controls.Add(new Label { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopLeft, Padding = new Padding(0, 6, 0, 0), AutoSize = true }, column, row);
        control.Margin = new Padding(3, 3, 14, 3);
        panel.Controls.Add(control, column + 1, row);
    }

    private static Button MakeButton(string text, string icon, int tab) => new()
    {
        Name = "btn" + new[] { "Moi", "Them", "Sua", "Xoa", "TimKiem", "Thoat" }[tab],
        Text = $"{icon}  {text}", Height = 42, Dock = DockStyle.Top, Margin = new Padding(0, 0, 0, 12),
        FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = Color.FromArgb(27, 63, 103), TabIndex = tab,
        TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(8, 0, 0, 0)
    };

    private static DataGridViewTextBoxColumn Column(string property, string header, int weight, int min, string? format = null) => new()
    {
        DataPropertyName = property, Name = property, HeaderText = header, FillWeight = weight, MinimumWidth = min,
        DefaultCellStyle = new DataGridViewCellStyle { Format = format ?? "" }, SortMode = DataGridViewColumnSortMode.NotSortable
    };
}
