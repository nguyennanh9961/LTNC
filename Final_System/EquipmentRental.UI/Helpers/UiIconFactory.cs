// [UI] Tạo icon vector bằng GDI+ (sắc nét trên mọi màn hình DPI, không dùng emoji)
using System.Drawing.Drawing2D;

namespace EquipmentRental.UI.Helpers;

public enum UiIconKind { Dashboard, Equipment, Customers, CreateRental, ReturnRental, Report, Refresh } // 7 icon đang sử dụng

public static class UiIconFactory
{
    public static Bitmap CreateIcon(UiIconKind kind, Color color, int size = 20)
    {
        var bmp = new Bitmap(size, size); // Ảnh nền trong suốt kích thước size x size
        using var g = Graphics.FromImage(bmp); // Lấy đối tượng vẽ GDI+
        g.SmoothingMode = SmoothingMode.AntiAlias; // Khử răng cưa đường nét
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.Clear(Color.Transparent);

        float s = size / 20f; // Hệ số scale từ tọa độ chuẩn 20x20
        using var pen = new Pen(color, 1.7f * s) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };

        switch (kind)
        {
            case UiIconKind.Dashboard: // 4 ô vuông lưới dashboard
                g.DrawRectangles(pen, (RectangleF[])[new(3 * s, 3 * s, 6 * s, 6 * s), new(11 * s, 3 * s, 6 * s, 6 * s), new(3 * s, 11 * s, 6 * s, 6 * s), new(11 * s, 11 * s, 6 * s, 6 * s)]);
                break;
            case UiIconKind.Equipment: // Hình hộp thiết bị 3D (cube)
                g.DrawPolygon(pen, (PointF[])[new(10 * s, 2.5f * s), new(17 * s, 6 * s), new(17 * s, 14 * s), new(10 * s, 17.5f * s), new(3 * s, 14 * s), new(3 * s, 6 * s)]);
                g.DrawLine(pen, 3 * s, 6 * s, 10 * s, 9.5f * s);
                g.DrawLine(pen, 17 * s, 6 * s, 10 * s, 9.5f * s);
                g.DrawLine(pen, 10 * s, 9.5f * s, 10 * s, 17.5f * s);
                break;
            case UiIconKind.Customers: // Hình người (đầu + vai)
                g.DrawEllipse(pen, 6.5f * s, 3.5f * s, 7 * s, 7 * s);
                g.DrawArc(pen, 3 * s, 12 * s, 14 * s, 8 * s, 195, 150);
                break;
            case UiIconKind.CreateRental: // Tờ phiếu kèm dấu cộng (+)
                g.DrawRectangle(pen, 4 * s, 2.5f * s, 12 * s, 15 * s);
                g.DrawLine(pen, 10 * s, 7 * s, 10 * s, 13 * s);
                g.DrawLine(pen, 7 * s, 10 * s, 13 * s, 10 * s);
                break;
            case UiIconKind.ReturnRental: // Mũi tên quay ngược trả thiết bị
                g.DrawArc(pen, 3.5f * s, 4 * s, 13 * s, 12 * s, 30, 290);
                g.DrawLine(pen, 4 * s, 4 * s, 4 * s, 8.5f * s);
                g.DrawLine(pen, 4 * s, 8.5f * s, 8.5f * s, 8.5f * s);
                break;
            case UiIconKind.Report: // Biểu đồ cột thống kê
                g.DrawLine(pen, 3 * s, 17 * s, 17 * s, 17 * s);
                g.DrawLine(pen, 6 * s, 17 * s, 6 * s, 11 * s);
                g.DrawLine(pen, 10 * s, 17 * s, 10 * s, 6 * s);
                g.DrawLine(pen, 14 * s, 17 * s, 14 * s, 9 * s);
                break;
            case UiIconKind.Refresh: // Mũi tên xoay làm mới
                g.DrawArc(pen, 3.5f * s, 3.5f * s, 13 * s, 13 * s, 20, 290);
                g.DrawLine(pen, 15.5f * s, 4 * s, 15.5f * s, 8 * s);
                g.DrawLine(pen, 11.5f * s, 8 * s, 15.5f * s, 8 * s);
                break;
        }
        return bmp; // Trả bitmap gán vào Button.Image
    }
}
