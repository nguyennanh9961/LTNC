#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace GUI;

partial class MainForm
{
    private System.ComponentModel.IContainer? components;
    private TableLayoutPanel root = null!;
    private Label title = null!;
    private GroupBox info = null!;
    private TableLayoutPanel fields = null!;
    private ComboBox cboPhongBan = null!;
    private TextBox txtMaNV = null!;
    private TextBox txtHoTen = null!;
    private FlowLayoutPanel gender = null!;
    private RadioButton rdoNam = null!;
    private RadioButton rdoNu = null!;
    private DateTimePicker dtpNgaySinh = null!;
    private TextBox txtDiaChi = null!;
    private TextBox txtLuong = null!;
    private Label lblPhongBan = null!;
    private Label lblMaNV = null!;
    private Label lblHoTen = null!;
    private Label lblGioiTinh = null!;
    private Label lblNgaySinh = null!;
    private Label lblDiaChi = null!;
    private Label lblLuong = null!;
    private GroupBox functions = null!;
    private TableLayoutPanel buttons = null!;
    private Button btnMoi = null!;
    private Button btnThem = null!;
    private Button btnSua = null!;
    private Button btnXoa = null!;
    private Button btnTimKiem = null!;
    private Button btnThoat = null!;
    private GroupBox list = null!;
    private DataGridView dgvNhanVien = null!;
    private DataGridViewTextBoxColumn colMaNV = null!;
    private DataGridViewTextBoxColumn colHoTen = null!;
    private DataGridViewTextBoxColumn colGioiTinh = null!;
    private DataGridViewTextBoxColumn colNgaySinh = null!;
    private DataGridViewTextBoxColumn colDiaChi = null!;
    private DataGridViewTextBoxColumn colLuong = null!;
    private DataGridViewTextBoxColumn colPhongBan = null!;
    private Label lblStatus = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        root = new TableLayoutPanel();
        title = new Label();
        info = new GroupBox();
        fields = new TableLayoutPanel();
        lblPhongBan = new Label();
        cboPhongBan = new ComboBox();
        lblMaNV = new Label();
        txtMaNV = new TextBox();
        lblHoTen = new Label();
        txtHoTen = new TextBox();
        lblGioiTinh = new Label();
        gender = new FlowLayoutPanel();
        rdoNam = new RadioButton();
        rdoNu = new RadioButton();
        lblNgaySinh = new Label();
        dtpNgaySinh = new DateTimePicker();
        lblDiaChi = new Label();
        txtDiaChi = new TextBox();
        lblLuong = new Label();
        txtLuong = new TextBox();
        functions = new GroupBox();
        buttons = new TableLayoutPanel();
        btnMoi = new Button();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        btnTimKiem = new Button();
        btnThoat = new Button();
        list = new GroupBox();
        dgvNhanVien = new DataGridView();
        lblStatus = new Label();
        root.SuspendLayout();
        info.SuspendLayout();
        fields.SuspendLayout();
        gender.SuspendLayout();
        functions.SuspendLayout();
        buttons.SuspendLayout();
        list.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
        SuspendLayout();
        // 
        // root
        // 
        root.ColumnCount = 2;
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 176F));
        root.Controls.Add(title, 0, 0);
        root.Controls.Add(info, 0, 1);
        root.Controls.Add(functions, 1, 1);
        root.Controls.Add(list, 0, 2);
        root.Controls.Add(lblStatus, 0, 3);
        root.Dock = DockStyle.Fill;
        root.Location = new Point(0, 0);
        root.Name = "root";
        root.Padding = new Padding(24, 12, 24, 14);
        root.RowCount = 4;
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 244F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        root.Size = new Size(1250, 700);
        root.TabIndex = 0;
        // 
        // title
        // 
        root.SetColumnSpan(title, 2);
        title.Dock = DockStyle.Fill;
        title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(27, 63, 103);
        title.Location = new Point(27, 12);
        title.Name = "title";
        title.Size = new Size(1196, 76);
        title.TabIndex = 0;
        title.Text = "QUẢN LÝ NHÂN VIÊN THEO PHÒNG BAN";
        title.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // info
        // 
        info.Controls.Add(fields);
        info.Dock = DockStyle.Fill;
        info.Location = new Point(27, 91);
        info.Name = "info";
        info.Padding = new Padding(16, 20, 16, 12);
        info.Size = new Size(1020, 238);
        info.TabIndex = 0;
        info.TabStop = false;
        info.Text = "Thông tin nhân viên";
        // 
        // fields
        // 
        fields.ColumnCount = 4;
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53F));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47F));
        fields.Controls.Add(lblPhongBan, 0, 0);
        fields.Controls.Add(cboPhongBan, 1, 0);
        fields.Controls.Add(lblMaNV, 0, 1);
        fields.Controls.Add(txtMaNV, 1, 1);
        fields.Controls.Add(lblHoTen, 0, 2);
        fields.Controls.Add(txtHoTen, 1, 2);
        fields.Controls.Add(lblGioiTinh, 0, 3);
        fields.Controls.Add(gender, 1, 3);
        fields.Controls.Add(lblNgaySinh, 2, 0);
        fields.Controls.Add(dtpNgaySinh, 3, 0);
        fields.Controls.Add(lblDiaChi, 2, 1);
        fields.Controls.Add(txtDiaChi, 3, 1);
        fields.Controls.Add(lblLuong, 2, 2);
        fields.Controls.Add(txtLuong, 3, 2);
        fields.Dock = DockStyle.Fill;
        fields.Location = new Point(16, 43);
        fields.Name = "fields";
        fields.RowCount = 4;
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        fields.Size = new Size(988, 183);
        fields.TabIndex = 0;
        // 
        // lblPhongBan
        // 
        lblPhongBan.AutoSize = true;
        lblPhongBan.Dock = DockStyle.Fill;
        lblPhongBan.Location = new Point(3, 0);
        lblPhongBan.Name = "lblPhongBan";
        lblPhongBan.Padding = new Padding(0, 6, 0, 0);
        lblPhongBan.Size = new Size(124, 45);
        lblPhongBan.TabIndex = 0;
        lblPhongBan.Text = "Phòng ban:";
        // 
        // cboPhongBan
        // 
        cboPhongBan.AccessibleName = "Phòng ban";
        cboPhongBan.Dock = DockStyle.Fill;
        cboPhongBan.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPhongBan.Location = new Point(133, 3);
        cboPhongBan.Margin = new Padding(3, 3, 14, 3);
        cboPhongBan.Name = "cboPhongBan";
        cboPhongBan.Size = new Size(371, 31);
        cboPhongBan.TabIndex = 0;
        // 
        // lblMaNV
        // 
        lblMaNV.AutoSize = true;
        lblMaNV.Dock = DockStyle.Fill;
        lblMaNV.Location = new Point(3, 45);
        lblMaNV.Name = "lblMaNV";
        lblMaNV.Padding = new Padding(0, 6, 0, 0);
        lblMaNV.Size = new Size(124, 45);
        lblMaNV.TabIndex = 1;
        lblMaNV.Text = "Mã nhân viên:";
        // 
        // txtMaNV
        // 
        txtMaNV.Dock = DockStyle.Fill;
        txtMaNV.Location = new Point(133, 48);
        txtMaNV.Margin = new Padding(3, 3, 14, 3);
        txtMaNV.MaxLength = 20;
        txtMaNV.Name = "txtMaNV";
        txtMaNV.Size = new Size(371, 30);
        txtMaNV.TabIndex = 1;
        // 
        // lblHoTen
        // 
        lblHoTen.AutoSize = true;
        lblHoTen.Dock = DockStyle.Fill;
        lblHoTen.Location = new Point(3, 90);
        lblHoTen.Name = "lblHoTen";
        lblHoTen.Padding = new Padding(0, 6, 0, 0);
        lblHoTen.Size = new Size(124, 45);
        lblHoTen.TabIndex = 2;
        lblHoTen.Text = "Họ và tên:";
        // 
        // txtHoTen
        // 
        txtHoTen.Dock = DockStyle.Fill;
        txtHoTen.Location = new Point(133, 93);
        txtHoTen.Margin = new Padding(3, 3, 14, 3);
        txtHoTen.MaxLength = 100;
        txtHoTen.Name = "txtHoTen";
        txtHoTen.Size = new Size(371, 30);
        txtHoTen.TabIndex = 2;
        // 
        // lblGioiTinh
        // 
        lblGioiTinh.AutoSize = true;
        lblGioiTinh.Dock = DockStyle.Fill;
        lblGioiTinh.Location = new Point(3, 135);
        lblGioiTinh.Name = "lblGioiTinh";
        lblGioiTinh.Padding = new Padding(0, 6, 0, 0);
        lblGioiTinh.Size = new Size(124, 48);
        lblGioiTinh.TabIndex = 3;
        lblGioiTinh.Text = "Giới tính:";
        // 
        // gender
        // 
        gender.Controls.Add(rdoNam);
        gender.Controls.Add(rdoNu);
        gender.Dock = DockStyle.Fill;
        gender.Location = new Point(133, 138);
        gender.Margin = new Padding(3, 3, 14, 3);
        gender.Name = "gender";
        gender.Size = new Size(371, 42);
        gender.TabIndex = 3;
        // 
        // rdoNam
        // 
        rdoNam.AutoSize = true;
        rdoNam.Checked = true;
        rdoNam.Location = new Point(3, 3);
        rdoNam.Name = "rdoNam";
        rdoNam.Size = new Size(68, 27);
        rdoNam.TabIndex = 0;
        rdoNam.TabStop = true;
        rdoNam.Text = "Nam";
        // 
        // rdoNu
        // 
        rdoNu.AutoSize = true;
        rdoNu.Location = new Point(77, 3);
        rdoNu.Name = "rdoNu";
        rdoNu.Size = new Size(54, 27);
        rdoNu.TabIndex = 1;
        rdoNu.Text = "Nữ";
        // 
        // lblNgaySinh
        // 
        lblNgaySinh.AutoSize = true;
        lblNgaySinh.Dock = DockStyle.Fill;
        lblNgaySinh.Location = new Point(521, 0);
        lblNgaySinh.Name = "lblNgaySinh";
        lblNgaySinh.Padding = new Padding(0, 6, 0, 0);
        lblNgaySinh.Size = new Size(119, 45);
        lblNgaySinh.TabIndex = 4;
        lblNgaySinh.Text = "Ngày sinh:";
        // 
        // dtpNgaySinh
        // 
        dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
        dtpNgaySinh.Dock = DockStyle.Fill;
        dtpNgaySinh.Format = DateTimePickerFormat.Custom;
        dtpNgaySinh.Location = new Point(646, 3);
        dtpNgaySinh.Margin = new Padding(3, 3, 14, 3);
        dtpNgaySinh.Name = "dtpNgaySinh";
        dtpNgaySinh.Size = new Size(328, 30);
        dtpNgaySinh.TabIndex = 4;
        dtpNgaySinh.Value = new DateTime(2000, 1, 1, 0, 0, 0, 0);
        // 
        // lblDiaChi
        // 
        lblDiaChi.AutoSize = true;
        lblDiaChi.Dock = DockStyle.Fill;
        lblDiaChi.Location = new Point(521, 45);
        lblDiaChi.Name = "lblDiaChi";
        lblDiaChi.Padding = new Padding(0, 6, 0, 0);
        lblDiaChi.Size = new Size(119, 45);
        lblDiaChi.TabIndex = 5;
        lblDiaChi.Text = "Địa chỉ:";
        // 
        // txtDiaChi
        // 
        txtDiaChi.Dock = DockStyle.Fill;
        txtDiaChi.Location = new Point(646, 48);
        txtDiaChi.Margin = new Padding(3, 3, 14, 3);
        txtDiaChi.MaxLength = 200;
        txtDiaChi.Name = "txtDiaChi";
        txtDiaChi.Size = new Size(328, 30);
        txtDiaChi.TabIndex = 5;
        // 
        // lblLuong
        // 
        lblLuong.AutoSize = true;
        lblLuong.Dock = DockStyle.Fill;
        lblLuong.Location = new Point(521, 90);
        lblLuong.Name = "lblLuong";
        lblLuong.Padding = new Padding(0, 6, 0, 0);
        lblLuong.Size = new Size(119, 45);
        lblLuong.TabIndex = 6;
        lblLuong.Text = "Lương (VNĐ):";
        // 
        // txtLuong
        // 
        txtLuong.Dock = DockStyle.Fill;
        txtLuong.Location = new Point(646, 93);
        txtLuong.Margin = new Padding(3, 3, 14, 3);
        txtLuong.MaxLength = 25;
        txtLuong.Name = "txtLuong";
        txtLuong.PlaceholderText = "Ví dụ: 8.500.000";
        txtLuong.Size = new Size(328, 30);
        txtLuong.TabIndex = 6;
        // 
        // functions
        // 
        functions.Controls.Add(buttons);
        functions.Dock = DockStyle.Fill;
        functions.Location = new Point(1064, 91);
        functions.Margin = new Padding(14, 3, 3, 3);
        functions.Name = "functions";
        functions.Padding = new Padding(12, 20, 12, 12);
        root.SetRowSpan(functions, 2);
        functions.Size = new Size(159, 562);
        functions.TabIndex = 1;
        functions.TabStop = false;
        functions.Text = "Chức năng";
        // 
        // buttons
        // 
        buttons.ColumnCount = 1;
        buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        buttons.Controls.Add(btnMoi, 0, 0);
        buttons.Controls.Add(btnThem, 0, 1);
        buttons.Controls.Add(btnSua, 0, 2);
        buttons.Controls.Add(btnXoa, 0, 3);
        buttons.Controls.Add(btnTimKiem, 0, 4);
        buttons.Controls.Add(btnThoat, 0, 5);
        buttons.Dock = DockStyle.Top;
        buttons.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
        buttons.Location = new Point(12, 43);
        buttons.Name = "buttons";
        buttons.RowCount = 6;
        buttons.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        buttons.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        buttons.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        buttons.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        buttons.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        buttons.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        buttons.Size = new Size(135, 324);
        buttons.TabIndex = 0;
        // 
        // btnMoi
        // 
        btnMoi.BackColor = Color.White;
        btnMoi.Dock = DockStyle.Top;
        btnMoi.FlatStyle = FlatStyle.Flat;
        btnMoi.ForeColor = Color.FromArgb(27, 63, 103);
        btnMoi.Location = new Point(0, 0);
        btnMoi.Margin = new Padding(0, 0, 0, 12);
        btnMoi.Name = "btnMoi";
        btnMoi.Padding = new Padding(8, 0, 0, 0);
        btnMoi.Size = new Size(135, 42);
        btnMoi.TabIndex = 0;
        btnMoi.Text = "▣  Mới";
        btnMoi.TextAlign = ContentAlignment.MiddleLeft;
        btnMoi.UseVisualStyleBackColor = false;
        // 
        // btnThem
        // 
        btnThem.BackColor = Color.White;
        btnThem.Dock = DockStyle.Top;
        btnThem.FlatStyle = FlatStyle.Flat;
        btnThem.ForeColor = Color.FromArgb(27, 63, 103);
        btnThem.Location = new Point(0, 54);
        btnThem.Margin = new Padding(0, 0, 0, 12);
        btnThem.Name = "btnThem";
        btnThem.Padding = new Padding(8, 0, 0, 0);
        btnThem.Size = new Size(135, 42);
        btnThem.TabIndex = 1;
        btnThem.Text = "+  Thêm";
        btnThem.TextAlign = ContentAlignment.MiddleLeft;
        btnThem.UseVisualStyleBackColor = false;
        // 
        // btnSua
        // 
        btnSua.BackColor = Color.White;
        btnSua.Dock = DockStyle.Top;
        btnSua.FlatStyle = FlatStyle.Flat;
        btnSua.ForeColor = Color.FromArgb(27, 63, 103);
        btnSua.Location = new Point(0, 108);
        btnSua.Margin = new Padding(0, 0, 0, 12);
        btnSua.Name = "btnSua";
        btnSua.Padding = new Padding(8, 0, 0, 0);
        btnSua.Size = new Size(135, 42);
        btnSua.TabIndex = 2;
        btnSua.Text = "✎  Sửa";
        btnSua.TextAlign = ContentAlignment.MiddleLeft;
        btnSua.UseVisualStyleBackColor = false;
        // 
        // btnXoa
        // 
        btnXoa.BackColor = Color.White;
        btnXoa.Dock = DockStyle.Top;
        btnXoa.FlatStyle = FlatStyle.Flat;
        btnXoa.ForeColor = Color.FromArgb(27, 63, 103);
        btnXoa.Location = new Point(0, 162);
        btnXoa.Margin = new Padding(0, 0, 0, 12);
        btnXoa.Name = "btnXoa";
        btnXoa.Padding = new Padding(8, 0, 0, 0);
        btnXoa.Size = new Size(135, 42);
        btnXoa.TabIndex = 3;
        btnXoa.Text = "×  Xóa";
        btnXoa.TextAlign = ContentAlignment.MiddleLeft;
        btnXoa.UseVisualStyleBackColor = false;
        // 
        // btnTimKiem
        // 
        btnTimKiem.BackColor = Color.White;
        btnTimKiem.Dock = DockStyle.Top;
        btnTimKiem.FlatStyle = FlatStyle.Flat;
        btnTimKiem.ForeColor = Color.FromArgb(27, 63, 103);
        btnTimKiem.Location = new Point(0, 216);
        btnTimKiem.Margin = new Padding(0, 0, 0, 12);
        btnTimKiem.Name = "btnTimKiem";
        btnTimKiem.Padding = new Padding(8, 0, 0, 0);
        btnTimKiem.Size = new Size(135, 42);
        btnTimKiem.TabIndex = 4;
        btnTimKiem.Text = "⌕  Tìm kiếm";
        btnTimKiem.TextAlign = ContentAlignment.MiddleLeft;
        btnTimKiem.UseVisualStyleBackColor = false;
        // 
        // btnThoat
        // 
        btnThoat.BackColor = Color.White;
        btnThoat.Dock = DockStyle.Top;
        btnThoat.FlatStyle = FlatStyle.Flat;
        btnThoat.ForeColor = Color.FromArgb(27, 63, 103);
        btnThoat.Location = new Point(0, 270);
        btnThoat.Margin = new Padding(0, 0, 0, 12);
        btnThoat.Name = "btnThoat";
        btnThoat.Padding = new Padding(8, 0, 0, 0);
        btnThoat.Size = new Size(135, 42);
        btnThoat.TabIndex = 5;
        btnThoat.Text = "\u23fb  Thoát";
        btnThoat.TextAlign = ContentAlignment.MiddleLeft;
        btnThoat.UseVisualStyleBackColor = false;
        // 
        // list
        // 
        list.Controls.Add(dgvNhanVien);
        list.Dock = DockStyle.Fill;
        list.Location = new Point(27, 346);
        list.Margin = new Padding(3, 14, 3, 3);
        list.Name = "list";
        list.Padding = new Padding(10, 22, 10, 10);
        list.Size = new Size(1020, 307);
        list.TabIndex = 2;
        list.TabStop = false;
        list.Text = "Danh sách nhân viên";
        // 
        // dgvNhanVien
        // 
        dgvNhanVien.AllowUserToAddRows = false;
        dgvNhanVien.AllowUserToDeleteRows = false;
        dgvNhanVien.AllowUserToResizeRows = false;
        dataGridViewCellStyle4.BackColor = Color.FromArgb(242, 246, 251);
        dgvNhanVien.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
        dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvNhanVien.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        dgvNhanVien.BackgroundColor = Color.White;
        dgvNhanVien.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle5.BackColor = Color.FromArgb(35, 73, 113);
        dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        dataGridViewCellStyle5.ForeColor = Color.White;
        dataGridViewCellStyle5.Padding = new Padding(0, 8, 0, 8);
        dgvNhanVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
        dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = SystemColors.Window;
        dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
        dataGridViewCellStyle6.ForeColor = SystemColors.ControlText;
        dataGridViewCellStyle6.Padding = new Padding(3, 6, 3, 6);
        dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(216, 231, 248);
        dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(20, 40, 60);
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
        dgvNhanVien.DefaultCellStyle = dataGridViewCellStyle6;
        dgvNhanVien.Dock = DockStyle.Fill;
        dgvNhanVien.EnableHeadersVisualStyles = false;
        dgvNhanVien.Location = new Point(10, 45);
        dgvNhanVien.MultiSelect = false;
        dgvNhanVien.Name = "dgvNhanVien";
        dgvNhanVien.ReadOnly = true;
        dgvNhanVien.RowHeadersWidth = 28;
        dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvNhanVien.Size = new Size(1000, 252);
        dgvNhanVien.TabIndex = 0;
        // 
        // lblStatus
        // 
        root.SetColumnSpan(lblStatus, 2);
        lblStatus.Dock = DockStyle.Fill;
        lblStatus.Font = new Font("Segoe UI", 9F);
        lblStatus.ForeColor = Color.FromArgb(90, 105, 120);
        lblStatus.Location = new Point(27, 656);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(1196, 30);
        lblStatus.TabIndex = 3;
        lblStatus.Text = "Đang nạp dữ liệu…";
        lblStatus.TextAlign = ContentAlignment.BottomLeft;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(245, 247, 251);
        ClientSize = new Size(1250, 700);
        Controls.Add(root);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(1150, 680);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản lý nhân viên – 24110202 – Nguyễn Đức Anh";
        Load += MainForm_Load;
        root.ResumeLayout(false);
        info.ResumeLayout(false);
        fields.ResumeLayout(false);
        fields.PerformLayout();
        gender.ResumeLayout(false);
        gender.PerformLayout();
        functions.ResumeLayout(false);
        buttons.ResumeLayout(false);
        list.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
        ResumeLayout(false);
    }
}
