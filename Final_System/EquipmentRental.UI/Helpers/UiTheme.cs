// [UI] Bộ token màu/font & helper giao diện dùng chung cho 6 Form (tránh lặp code ở từng Form)
using System.Reflection;
using EquipmentRental.Business.DTOs;

namespace EquipmentRental.UI.Helpers;

public static class UiTheme
{
    // --- Bảng màu Flat Design (Industrial Slate + Stock Green) ---
    public static readonly Color SidebarBg = Color.FromArgb(15, 23, 42); // Nền thanh Sidebar tối
    public static readonly Color SidebarActive = Color.FromArgb(30, 41, 59); // Nền nút Sidebar đang chọn
    public static readonly Color SidebarAccent = Color.FromArgb(16, 185, 129); // Màu nhấn icon active
    public static readonly Color SidebarMuted = Color.FromArgb(148, 163, 184); // Màu icon chưa chọn
    public static readonly Color MutedBg = Color.FromArgb(241, 245, 249); // Nền trung tính (banner reset)
    public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42); // Chữ chính tương phản cao
    public static readonly Color TextSecondary = Color.FromArgb(71, 85, 105); // Chữ phụ

    // --- Màu badge trạng thái ngữ nghĩa (nền dịu + chữ đậm tương phản) ---
    public static readonly Color SuccessBg = Color.FromArgb(236, 253, 245); // Xanh lá (Sẵn sàng / Đã trả / Thanh toán / Hoàn cọc)
    public static readonly Color SuccessText = Color.FromArgb(6, 95, 70);
    public static readonly Color InfoBg = Color.FromArgb(219, 234, 254); // Xanh dương (Đang thuê / Đặt cọc)
    public static readonly Color InfoText = Color.FromArgb(30, 64, 175);
    public static readonly Color WarningBg = Color.FromArgb(254, 243, 199); // Vàng cam (Bảo trì / Hoàn cọc / Thu thêm)
    public static readonly Color WarningText = Color.FromArgb(146, 64, 14);
    public static readonly Color DangerBg = Color.FromArgb(254, 226, 226); // Đỏ (Quá hạn / Ngưng dùng)
    public static readonly Color DangerText = Color.FromArgb(153, 27, 27);

    public static readonly Font BoldFont = new("Segoe UI", 9.5F, FontStyle.Bold); // Font in đậm dùng cho badge

    // --- Tắt tự sinh cột & bật DoubleBuffered chống giật/nháy cho nhiều DataGridView ---
    public static void InitGrids(params DataGridView[] grids)
    {
        foreach (var dgv in grids)
        {
            dgv.AutoGenerateColumns = false; // Chỉ hiện đúng các cột cấu hình trong Designer
            EnableDoubleBuffering(dgv); // Vẽ mượt hơn khi cuộn/cập nhật dữ liệu
        }
    }

    public static void EnableDoubleBuffering(DataGridView dgv) => // Bật property protected DoubleBuffered qua Reflection
        typeof(DataGridView).InvokeMember("DoubleBuffered",
            BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
            null, dgv, [true]);

    // --- [EVENT] Tô màu badge cho cột trạng thái trong sự kiện CellFormatting ---
    public static void FormatStatusColumn(DataGridView dgv, DataGridViewCellFormattingEventArgs e, string colName)
    {
        if (dgv.Columns[e.ColumnIndex].Name == colName && e.Value != null)
            ApplyStatusBadgeStyle(e.CellStyle!, e.Value.ToString());
    }

    public static void ApplyStatusBadgeStyle(DataGridViewCellStyle style, string? status) // Ánh xạ chuỗi trạng thái -> cặp màu (Nền, Chữ)
    {
        var colors = status switch
        {
            "Sẵn sàng" or "Đã trả" or "Thanh toán" => (SuccessBg, SuccessText), // Nhóm hoàn tất / tốt
            "Đang thuê" or "Đặt cọc" => (InfoBg, InfoText), // Nhóm đang hoạt động
            "Bảo trì" or "Hoàn cọc" => (WarningBg, WarningText), // Nhóm lưu ý
            "Quá hạn" or "Ngưng dùng" => (DangerBg, DangerText), // Nhóm cảnh báo đỏ
            _ => default
        };
        if (colors == default) return; // Không khớp thì giữ mặc định
        style.Font = BoldFont;
        style.BackColor = style.SelectionBackColor = colors.Item1; // Giữ màu badge cả khi dòng đang được chọn
        style.ForeColor = style.SelectionForeColor = colors.Item2;
    }

    // --- Gắn toàn bộ lỗi FieldErrors từ Business vào ErrorProvider của từng control ---
    public static void ApplyErrors(ErrorProvider ep, ServiceResult result, params (string Key, Control Ctrl)[] map)
    {
        ep.Clear(); // Xóa icon lỗi cũ
        foreach (var (key, ctrl) in map)
            if (result.FieldErrors.TryGetValue(key, out string? err)) ep.SetError(ctrl, err); // Gắn icon lỗi đỏ cạnh ô nhập sai
    }

    // --- Wrapper MessageBox ngắn gọn dùng chung toàn UI ---
    public static void Msg(IWin32Window owner, string text, string title, MessageBoxIcon icon = MessageBoxIcon.Information) =>
        MessageBox.Show(owner, text, title, MessageBoxButtons.OK, icon); // Hiện thông báo OK

    public static bool Confirm(IWin32Window owner, string text, string title) =>
        MessageBox.Show(owner, text, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes; // Hỏi xác nhận Yes/No

    public static string FormatVnd(decimal amount) => $"{amount:N0} đ"; // Định dạng tiền tệ Việt Nam VD: 1,950,000 đ
}
