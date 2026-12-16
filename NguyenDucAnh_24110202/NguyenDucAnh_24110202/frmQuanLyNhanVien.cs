using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using NguyenDucAnh_24110202.BUS;
using NguyenDucAnh_24110202.Entity;

namespace NguyenDucAnh_24110202
{
    public partial class frmQuanLyNhanVien : Form
    {
        private readonly PhongBanBUS _phongBanBUS;
        private readonly NhanVienBUS _nhanVienBUS;
        private List<NhanVienDTO> _danhSachNhanVien = new List<NhanVienDTO>();
        private bool _isBinding = false;

        public frmQuanLyNhanVien()
        {
            InitializeComponent();
            _phongBanBUS = new PhongBanBUS();
            _nhanVienBUS = new NhanVienBUS();

            // Câu 1 b): Enter thực hiện nút Thêm; Esc thực hiện nút Thoát
            this.AcceptButton = btnThem;
            this.CancelButton = btnThoat;

            // Cấu hình căn lề cho các cột trên DataGridView
            colMaNV.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colGioiTinh.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colNgaySinh.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colLuong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            // Dùng các cột đã thiết kế
            dgvNhanVien.AutoGenerateColumns = false;
        }

        private void frmQuanLyNhanVien_Load(object sender, EventArgs e)
        {
            // Khởi tạo icon đẹp cho các nút theo đúng hình mẫu đề bài
            InitializeButtonIcons();

            try
            {
                // Khởi tạo CSDL và áp dụng Migration tự động (Câu 2 b)
                _nhanVienBUS.InitializeDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message +
                    "\n\nVui lòng kiểm tra lại dịch vụ SQL Server và chuỗi kết nối trong App.config.",
                    "Cảnh báo kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Nạp dữ liệu ComboBox Phòng ban và DataGridView Nhân viên
            LoadDanhSachPhongBan();
            LoadDanhSachNhanVien();

            // Câu 1 c): Khi Form Load -> làm sạch dữ liệu nhập, bỏ chọn dòng, đưa con trỏ về txtMaNV,
            // bật Thêm, tắt Sửa/Xóa, ComboBox ở trạng thái chưa chọn
            ResetForm();
        }

        #region Khởi tạo Icon nút chức năng (Vector GDI+)
        private void InitializeButtonIcons()
        {
            btnMoi.Image = CreateDocumentIcon();
            btnThem.Image = CreatePlusIcon();
            btnSua.Image = CreatePencilIcon();
            btnXoa.Image = CreateCrossIcon();
            btnTimKiem.Image = CreateSearchIcon();
            btnThoat.Image = CreatePowerIcon();
        }

        private Bitmap CreateDocumentIcon()
        {
            var bmp = new Bitmap(20, 20);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.FromArgb(30, 144, 255), 2f);
            g.DrawRectangle(pen, 3, 2, 13, 15);
            g.DrawLine(pen, 6, 6, 13, 6);
            g.DrawLine(pen, 6, 10, 13, 10);
            g.DrawLine(pen, 6, 13, 10, 13);
            return bmp;
        }

        private Bitmap CreatePlusIcon()
        {
            var bmp = new Bitmap(20, 20);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(Color.FromArgb(76, 175, 80));
            g.FillRectangle(brush, 8, 3, 4, 14);
            g.FillRectangle(brush, 3, 8, 14, 4);
            return bmp;
        }

        private Bitmap CreatePencilIcon()
        {
            var bmp = new Bitmap(20, 20);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.FromArgb(255, 152, 0), 2.5f);
            g.DrawLine(pen, 4, 16, 15, 5);
            g.DrawLine(pen, 13, 3, 17, 7);
            using var brush = new SolidBrush(Color.FromArgb(230, 81, 0));
            g.FillPolygon(brush, new Point[] { new Point(2, 18), new Point(3, 13), new Point(7, 17) });
            return bmp;
        }

        private Bitmap CreateCrossIcon()
        {
            var bmp = new Bitmap(20, 20);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.FromArgb(229, 57, 53), 2.5f);
            g.DrawLine(pen, 4, 4, 16, 16);
            g.DrawLine(pen, 16, 4, 4, 16);
            return bmp;
        }

        private Bitmap CreateSearchIcon()
        {
            var bmp = new Bitmap(20, 20);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.FromArgb(33, 150, 243), 2.2f);
            g.DrawEllipse(pen, 3, 3, 10, 10);
            g.DrawLine(pen, 11, 11, 17, 17);
            return bmp;
        }

        private Bitmap CreatePowerIcon()
        {
            var bmp = new Bitmap(20, 20);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.FromArgb(211, 47, 47), 2.2f);
            g.DrawArc(pen, 3, 3, 14, 14, -50, 280);
            g.DrawLine(pen, 10, 2, 10, 9);
            return bmp;
        }
        #endregion

        #region Nạp dữ liệu
        private void LoadDanhSachPhongBan()
        {
            try
            {
                var phongBans = _phongBanBUS.GetAll();

                // Tạo danh sách có mục mặc định để thể hiện trạng thái chưa chọn
                var list = new List<PhongBan>
                {
                    new PhongBan { MaPB = string.Empty, TenPB = "[ Chọn phòng ban ]" }
                };
                list.AddRange(phongBans);

                cboPhongBan.DataSource = list;
                cboPhongBan.DisplayMember = "TenPB";
                cboPhongBan.ValueMember = "MaPB";
                cboPhongBan.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách phòng ban: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachNhanVien()
        {
            try
            {
                _isBinding = true;
                _danhSachNhanVien = _nhanVienBUS.GetAllDTO();
                dgvNhanVien.DataSource = null;
                dgvNhanVien.DataSource = _danhSachNhanVien;
                dgvNhanVien.ClearSelection();
                dgvNhanVien.CurrentCell = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách nhân viên: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isBinding = false;
            }
        }
        #endregion

        #region Câu 1 c) & Các chức năng nút bấm
        /// <summary>
        /// Câu 1 c): Làm sạch dữ liệu nhập, bỏ chọn dòng hiện tại, đưa con trỏ về txtMaNV;
        /// bật nút Thêm, tắt Sửa và Xóa; ComboBox ở trạng thái chưa chọn.
        /// </summary>
        private void ResetForm()
        {
            _isBinding = true;
            try
            {
                txtMaNV.Clear();
                txtMaNV.ReadOnly = false;
                txtHoTen.Clear();
                rdoNam.Checked = true;
                rdoNu.Checked = false;
                dtpNgaySinh.Value = new DateTime(2000, 1, 1);
                txtDiaChi.Clear();
                txtLuong.Clear();

                // ComboBox ở trạng thái chưa chọn
                if (cboPhongBan.Items.Count > 0)
                {
                    cboPhongBan.SelectedIndex = 0;
                }

                // Bỏ chọn dòng hiện tại trên DataGridView
                dgvNhanVien.ClearSelection();
                dgvNhanVien.CurrentCell = null;

                // Bật nút Thêm, tắt Sửa và Xóa
                btnThem.Enabled = true;
                btnSua.Enabled = false;
                btnXoa.Enabled = false;

                // Đưa con trỏ về txtMaNV
                txtMaNV.Focus();
            }
            finally
            {
                _isBinding = false;
            }
        }

        private void btnMoi_Click(object sender, EventArgs e)
        {
            ResetForm();
            LoadDanhSachNhanVien();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // Thu thập và chuyển đổi dữ liệu từ giao diện
                NhanVien nv = GetNhanVienFromInput();

                // Gọi tầng BUS xử lý nghiệp vụ
                _nhanVienBUS.ThemNhanVien(nv);

                MessageBox.Show("Thêm mới nhân viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDanhSachNhanVien();
                ResetForm();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Lỗi kiểm tra dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thêm mới nhân viên thất bại: " + ex.Message, "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaNV.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên từ danh sách cần sửa!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                NhanVien nv = GetNhanVienFromInput();

                // Gọi tầng BUS cập nhật
                _nhanVienBUS.SuaNhanVien(nv);

                MessageBox.Show("Cập nhật thông tin nhân viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDanhSachNhanVien();
                ResetForm();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Lỗi kiểm tra dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cập nhật nhân viên thất bại: " + ex.Message, "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string maNV = txtMaNV.Text.Trim();
                if (string.IsNullOrWhiteSpace(maNV))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên từ danh sách cần xóa!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string hoTen = txtHoTen.Text.Trim();
                var confirm = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa nhân viên [{maNV}] {(string.IsNullOrEmpty(hoTen) ? "" : "- " + hoTen)} không?",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

                if (confirm == DialogResult.Yes)
                {
                    _nhanVienBUS.XoaNhanVien(maNV);

                    MessageBox.Show("Xóa nhân viên thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadDanhSachNhanVien();
                    ResetForm();
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Lỗi yêu cầu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xóa nhân viên thất bại: " + ex.Message, "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                // Cho phép tìm kiếm theo Mã NV hoặc Họ tên (từ ô nhập) hoặc theo Phòng ban được chọn
                string keyword = !string.IsNullOrWhiteSpace(txtMaNV.Text) ? txtMaNV.Text.Trim() : txtHoTen.Text.Trim();
                string maPB = cboPhongBan.SelectedValue?.ToString() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(keyword) && string.IsNullOrWhiteSpace(maPB))
                {
                    // Nếu chưa nhập điều kiện gì, nạp lại tất cả
                    LoadDanhSachNhanVien();
                    return;
                }

                var ketQua = _nhanVienBUS.TimKiem(keyword, maPB);

                _isBinding = true;
                dgvNhanVien.DataSource = null;
                dgvNhanVien.DataSource = ketQua;
                dgvNhanVien.ClearSelection();
                dgvNhanVien.CurrentCell = null;
                _isBinding = false;

                if (ketQua.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy nhân viên nào phù hợp với điều kiện tìm kiếm!",
                        "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isBinding = false;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmQuanLyNhanVien_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Câu 1 b) & Câu 4 d): Xác nhận khi đóng bằng nút Thoát, nút X hoặc Esc.
            // Tránh hiển thị hai lần hộp thoại đóng Form.
            var result = MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình?", "Xác nhận thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }
        #endregion

        #region Sự kiện DataGridView & Câu 1 c)
        /// <summary>
        /// Câu 1 c): Khi chọn dòng hợp lệ: tắt Thêm, bật Sửa/Xóa và không cho sửa mã.
        /// </summary>
        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvNhanVien.Rows.Count)
            {
                return;
            }

            var row = dgvNhanVien.Rows[e.RowIndex];
            if (row.DataBoundItem is NhanVienDTO nv)
            {
                DisplayNhanVien(nv);
            }
        }

        private void dgvNhanVien_SelectionChanged(object sender, EventArgs e)
        {
            if (_isBinding) return;

            if (dgvNhanVien.CurrentRow != null && dgvNhanVien.CurrentRow.Index >= 0)
            {
                if (dgvNhanVien.CurrentRow.DataBoundItem is NhanVienDTO nv)
                {
                    DisplayNhanVien(nv);
                }
            }
        }

        private void DisplayNhanVien(NhanVienDTO nv)
        {
            // Điền dữ liệu lên các điều khiển
            txtMaNV.Text = nv.MaNV;
            txtHoTen.Text = nv.HoTen;

            if (nv.GioiTinh)
            {
                rdoNam.Checked = true;
            }
            else
            {
                rdoNu.Checked = true;
            }

            dtpNgaySinh.Value = (nv.NgaySinh >= dtpNgaySinh.MinDate && nv.NgaySinh <= dtpNgaySinh.MaxDate)
                ? nv.NgaySinh
                : DateTime.Today;

            txtDiaChi.Text = nv.DiaChi;
            txtLuong.Text = nv.Luong.ToString("0.##");

            if (!string.IsNullOrEmpty(nv.MaPB))
            {
                cboPhongBan.SelectedValue = nv.MaPB;
            }
            else
            {
                cboPhongBan.SelectedIndex = 0;
            }

            // Câu 1 c): Khi chọn dòng hợp lệ:
            // - Tắt Thêm
            // - Bật Sửa và Xóa
            // - Không cho sửa mã (txtMaNV.ReadOnly = true)
            btnThem.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            txtMaNV.ReadOnly = true;
        }
        #endregion

        #region Helper: Thu thập dữ liệu nhập
        private NhanVien GetNhanVienFromInput()
        {
            string maNV = txtMaNV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            bool gioiTinh = rdoNam.Checked;
            DateTime ngaySinh = dtpNgaySinh.Value;
            string diaChi = txtDiaChi.Text.Trim();
            string maPB = cboPhongBan.SelectedValue?.ToString() ?? string.Empty;

            // Xử lý chuyển đổi lương hỗ trợ nhiều định dạng số: 8.500.000, 8500000, 8500000.00
            string raw = txtLuong.Text.Trim().Replace(" ", "");
            if (string.IsNullOrWhiteSpace(raw))
            {
                throw new ArgumentException("Lương nhân viên không được để trống!");
            }

            if (raw.Contains('.') && raw.Contains(','))
            {
                if (raw.LastIndexOf(',') > raw.LastIndexOf('.'))
                    raw = raw.Replace(".", "").Replace(",", ".");
                else
                    raw = raw.Replace(",", "");
            }
            else if (raw.Contains('.'))
            {
                int dotCount = raw.Count(c => c == '.');
                if (dotCount > 1 || (raw.Length - raw.LastIndexOf('.') - 1 == 3))
                    raw = raw.Replace(".", "");
            }
            else if (raw.Contains(','))
            {
                int commaCount = raw.Count(c => c == ',');
                if (commaCount > 1 || (raw.Length - raw.LastIndexOf(',') - 1 == 3))
                    raw = raw.Replace(",", "");
                else
                    raw = raw.Replace(",", ".");
            }

            if (!decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal luong))
            {
                throw new ArgumentException("Lương nhân viên phải là định dạng số hợp lệ!");
            }

            return new NhanVien
            {
                MaNV = maNV,
                HoTen = hoTen,
                GioiTinh = gioiTinh,
                NgaySinh = ngaySinh,
                DiaChi = string.IsNullOrWhiteSpace(diaChi) ? null : diaChi,
                Luong = luong,
                MaPB = maPB
            };
        }
        #endregion
    }
}
