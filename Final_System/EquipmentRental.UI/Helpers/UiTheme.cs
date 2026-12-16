using System.Drawing.Drawing2D;
using System.Reflection;

namespace EquipmentRental.UI.Helpers;

/// <summary>
/// Bộ Token thiết kế UI/UX Pro Max (Industrial Slate + Stock Green Flat Design App Shell).
/// </summary>
public static class UiTheme
{
    // Sidebar & Navigation
    public static readonly Color SidebarBg = Color.FromArgb(15, 23, 42);         // #0F172A
    public static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);      // #1E293B
    public static readonly Color SidebarActive = Color.FromArgb(30, 41, 59);     // #1E293B
    public static readonly Color SidebarAccent = Color.FromArgb(16, 185, 129);   // #10B981
    public static readonly Color SidebarText = Color.FromArgb(248, 250, 252);    // #F8FAFC
    public static readonly Color SidebarMuted = Color.FromArgb(148, 163, 184);   // #94A3B8

    // Surfaces & Borders
    public static readonly Color CanvasBg = Color.FromArgb(248, 250, 252);       // #F8FAFC
    public static readonly Color CardBg = Color.White;                           // #FFFFFF
    public static readonly Color MutedBg = Color.FromArgb(241, 245, 249);        // #F1F5F9
    public static readonly Color Border = Color.FromArgb(226, 232, 240);         // #E2E8F0

    // Text
    public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);       // #0F172A
    public static readonly Color TextSecondary = Color.FromArgb(71, 85, 105);    // #475569

    // Actions
    public static readonly Color Primary = Color.FromArgb(51, 65, 85);           // #334155
    public static readonly Color PrimaryHover = Color.FromArgb(30, 41, 59);      // #1E293B
    public static readonly Color Secondary = Color.FromArgb(71, 85, 105);        // #475569
    public static readonly Color Accent = Color.FromArgb(4, 120, 87);            // #047857 (Contrast >= 5.4:1 with White)
    public static readonly Color AccentHover = Color.FromArgb(6, 95, 70);        // #065F46
    public static readonly Color Destructive = Color.FromArgb(220, 38, 38);      // #DC2626
    public static readonly Color DestructiveHover = Color.FromArgb(185, 28, 28); // #B91C1C

    // Semantic Status Badges (Soft bg + high-contrast text)
    public static readonly Color SuccessBg = Color.FromArgb(236, 253, 245);
    public static readonly Color SuccessText = Color.FromArgb(6, 95, 70);
    public static readonly Color InfoBg = Color.FromArgb(219, 234, 254);
    public static readonly Color InfoText = Color.FromArgb(30, 64, 175);
    public static readonly Color WarningBg = Color.FromArgb(254, 243, 199);
    public static readonly Color WarningText = Color.FromArgb(146, 64, 14);
    public static readonly Color DangerBg = Color.FromArgb(254, 226, 226);
    public static readonly Color DangerText = Color.FromArgb(153, 27, 27);

    public static readonly Font BodyFont = new("Segoe UI", 9.5F, FontStyle.Regular);
    public static readonly Font BoldFont = new("Segoe UI", 9.5F, FontStyle.Bold);
    public static readonly Font HeaderFont = new("Segoe UI", 10F, FontStyle.Bold);
    public static readonly Font TitleFont = new("Segoe UI", 14F, FontStyle.Bold);
    public static readonly Font MonoFont = new("Consolas", 9.5F, FontStyle.Regular);

    public static void ApplyCardBorder(Panel panel)
    {
        panel.BackColor = CardBg;
        panel.Paint += (_, e) =>
        {
            using var pen = new Pen(Border, 1f);
            Rectangle rect = new(0, 0, Math.Max(0, panel.Width - 1), Math.Max(0, panel.Height - 1));
            e.Graphics.SmoothingMode = SmoothingMode.None;
            e.Graphics.DrawRectangle(pen, rect);
        };
    }

    public static void EnableDoubleBuffering(DataGridView dgv)
    {
        typeof(DataGridView).InvokeMember(
            "DoubleBuffered",
            BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
            null,
            dgv,
            [true]);
    }

    public static void StyleDataGridView(DataGridView dgv)
    {
        EnableDoubleBuffering(dgv);

        dgv.BackgroundColor = CardBg;
        dgv.BorderStyle = BorderStyle.FixedSingle;
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgv.GridColor = Border;
        dgv.EnableHeadersVisualStyles = false;
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgv.ColumnHeadersHeight = 40;
        dgv.RowTemplate.Height = 36;
        dgv.RowHeadersVisible = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.AllowUserToResizeRows = false;

        dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Primary,
            ForeColor = Color.White,
            Font = HeaderFont,
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(10, 0, 10, 0),
            SelectionBackColor = Primary,
            SelectionForeColor = Color.White
        };

        dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = CardBg,
            ForeColor = TextPrimary,
            Font = BodyFont,
            Padding = new Padding(10, 4, 10, 4),
            SelectionBackColor = Color.FromArgb(226, 232, 240),
            SelectionForeColor = TextPrimary
        };

        dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = MutedBg,
            ForeColor = TextPrimary,
            Font = BodyFont,
            Padding = new Padding(10, 4, 10, 4),
            SelectionBackColor = Color.FromArgb(226, 232, 240),
            SelectionForeColor = TextPrimary
        };
    }

    public static void StyleButton(Button btn, Color backColor, Color hoverColor, Color foreColor)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = hoverColor;
        btn.BackColor = backColor;
        btn.ForeColor = foreColor;
        btn.Font = BoldFont;
        btn.Cursor = Cursors.Hand;
        if (btn.Height < 36)
        {
            btn.Height = 36;
        }
    }

    public static void StyleOutlineButton(Button btn)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 1;
        btn.FlatAppearance.BorderColor = Border;
        btn.FlatAppearance.MouseOverBackColor = MutedBg;
        btn.BackColor = CardBg;
        btn.ForeColor = TextPrimary;
        btn.Font = BoldFont;
        btn.Cursor = Cursors.Hand;
        if (btn.Height < 36)
        {
            btn.Height = 36;
        }
    }

    public static void ApplyStatusBadgeStyle(DataGridViewCellStyle style, string? status)
    {
        style.Font = BoldFont;
        switch (status)
        {
            case "Sẵn sàng":
            case "Đã trả":
            case "Thanh toán":
                style.BackColor = SuccessBg;
                style.ForeColor = SuccessText;
                style.SelectionBackColor = SuccessBg;
                style.SelectionForeColor = SuccessText;
                break;

            case "Đang thuê":
            case "Đặt cọc":
                style.BackColor = InfoBg;
                style.ForeColor = InfoText;
                style.SelectionBackColor = InfoBg;
                style.SelectionForeColor = InfoText;
                break;

            case "Bảo trì":
            case "Hoàn cọc":
                style.BackColor = WarningBg;
                style.ForeColor = WarningText;
                style.SelectionBackColor = WarningBg;
                style.SelectionForeColor = WarningText;
                break;

            case "Quá hạn":
            case "Ngưng dùng":
                style.BackColor = DangerBg;
                style.ForeColor = DangerText;
                style.SelectionBackColor = DangerBg;
                style.SelectionForeColor = DangerText;
                break;
        }
    }

    public static string FormatVnd(decimal amount) => $"{amount:N0} đ";
}
