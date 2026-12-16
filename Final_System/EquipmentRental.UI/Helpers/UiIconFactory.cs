using System.Drawing.Drawing2D;

namespace EquipmentRental.UI.Helpers;

public enum UiIconKind
{
    Dashboard,
    Equipment,
    Customers,
    CreateRental,
    ReturnRental,
    Report,
    Search,
    Plus,
    Refresh,
    Save,
    Trash
}

/// <summary>
/// Tạo icon vector sắc nét 20x20 bằng GDI+ (tuân thủ quy tắc không dùng emoji làm icon điều hướng).
/// </summary>
public static class UiIconFactory
{
    public static Bitmap CreateIcon(UiIconKind kind, Color color, int size = 20)
    {
        var bmp = new Bitmap(size, size);
        using Graphics g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.Clear(Color.Transparent);

        float scale = size / 20f;
        using var pen = new Pen(color, 1.7f * scale)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };

        switch (kind)
        {
            case UiIconKind.Dashboard:
                g.DrawRectangle(pen, 3 * scale, 3 * scale, 6 * scale, 6 * scale);
                g.DrawRectangle(pen, 11 * scale, 3 * scale, 6 * scale, 6 * scale);
                g.DrawRectangle(pen, 3 * scale, 11 * scale, 6 * scale, 6 * scale);
                g.DrawRectangle(pen, 11 * scale, 11 * scale, 6 * scale, 6 * scale);
                break;

            case UiIconKind.Equipment:
                g.DrawPolygon(pen, new[]
                {
                    new PointF(10 * scale, 2.5f * scale),
                    new PointF(17 * scale, 6 * scale),
                    new PointF(17 * scale, 14 * scale),
                    new PointF(10 * scale, 17.5f * scale),
                    new PointF(3 * scale, 14 * scale),
                    new PointF(3 * scale, 6 * scale)
                });
                g.DrawLine(pen, 3 * scale, 6 * scale, 10 * scale, 9.5f * scale);
                g.DrawLine(pen, 17 * scale, 6 * scale, 10 * scale, 9.5f * scale);
                g.DrawLine(pen, 10 * scale, 9.5f * scale, 10 * scale, 17.5f * scale);
                break;

            case UiIconKind.Customers:
                g.DrawEllipse(pen, 6.5f * scale, 3.5f * scale, 7 * scale, 7 * scale);
                g.DrawArc(pen, 3 * scale, 12 * scale, 14 * scale, 8 * scale, 195, 150);
                break;

            case UiIconKind.CreateRental:
                g.DrawRectangle(pen, 4 * scale, 2.5f * scale, 12 * scale, 15 * scale);
                g.DrawLine(pen, 10 * scale, 7 * scale, 10 * scale, 13 * scale);
                g.DrawLine(pen, 7 * scale, 10 * scale, 13 * scale, 10 * scale);
                break;

            case UiIconKind.ReturnRental:
                g.DrawArc(pen, 3.5f * scale, 4 * scale, 13 * scale, 12 * scale, 30, 290);
                g.DrawLine(pen, 4 * scale, 4 * scale, 4 * scale, 8.5f * scale);
                g.DrawLine(pen, 4 * scale, 8.5f * scale, 8.5f * scale, 8.5f * scale);
                break;

            case UiIconKind.Report:
                g.DrawLine(pen, 3 * scale, 17 * scale, 17 * scale, 17 * scale);
                g.DrawLine(pen, 6 * scale, 17 * scale, 6 * scale, 11 * scale);
                g.DrawLine(pen, 10 * scale, 17 * scale, 10 * scale, 6 * scale);
                g.DrawLine(pen, 14 * scale, 17 * scale, 14 * scale, 9 * scale);
                break;

            case UiIconKind.Search:
                g.DrawEllipse(pen, 3.5f * scale, 3.5f * scale, 10 * scale, 10 * scale);
                g.DrawLine(pen, 12 * scale, 12 * scale, 17 * scale, 17 * scale);
                break;

            case UiIconKind.Plus:
                g.DrawLine(pen, 10 * scale, 4 * scale, 10 * scale, 16 * scale);
                g.DrawLine(pen, 4 * scale, 10 * scale, 16 * scale, 10 * scale);
                break;

            case UiIconKind.Refresh:
                g.DrawArc(pen, 3.5f * scale, 3.5f * scale, 13 * scale, 13 * scale, 20, 290);
                g.DrawLine(pen, 15.5f * scale, 4 * scale, 15.5f * scale, 8 * scale);
                g.DrawLine(pen, 11.5f * scale, 8 * scale, 15.5f * scale, 8 * scale);
                break;

            case UiIconKind.Save:
                g.DrawRectangle(pen, 3 * scale, 3 * scale, 14 * scale, 14 * scale);
                g.DrawRectangle(pen, 6 * scale, 3 * scale, 7 * scale, 4.5f * scale);
                g.DrawRectangle(pen, 5.5f * scale, 11 * scale, 9 * scale, 6 * scale);
                break;

            case UiIconKind.Trash:
                g.DrawLine(pen, 4 * scale, 5.5f * scale, 16 * scale, 5.5f * scale);
                g.DrawLine(pen, 8 * scale, 3 * scale, 12 * scale, 3 * scale);
                g.DrawRectangle(pen, 5.5f * scale, 5.5f * scale, 9 * scale, 11.5f * scale);
                break;
        }

        return bmp;
    }
}
