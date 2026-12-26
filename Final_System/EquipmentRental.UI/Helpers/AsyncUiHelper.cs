// [UI] [ASYNC] Helper thực thi async/await an toàn trên WinForms: chống xung đột DbContext, double-click & ObjectDisposedException
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace EquipmentRental.UI.Helpers;

public static class AsyncUiHelper
{
    // Mỗi Form có 1 SemaphoreSlim riêng (ConditionalWeakTable tự giải phóng khi Form bị GC)
    private static readonly ConditionalWeakTable<Form, SemaphoreSlim> FormLocks = new();

    public static async Task RunAsync(Form owner, Func<Task> action, params Control[] controlsToLock)
    {
        if (owner.IsDisposed) return; // Form đã đóng thì không chạy

        SemaphoreSlim gate = FormLocks.GetValue(owner, _ => new SemaphoreSlim(1, 1)); // Lấy/tạo khóa tuần tự (tối đa 1 truy vấn cùng lúc)
        await gate.WaitAsync(); // Chờ truy vấn trước trên Form này chạy xong để tránh lỗi "open DataReader" của EF Core
        try
        {
            if (owner.IsDisposed) return; // Kiểm tra lại sau khi chờ khóa
            bool[] prevEnabled = controlsToLock.Select(c => c.Enabled).ToArray(); // Lưu trạng thái Enabled ban đầu của các nút
            Cursor prevCursor = owner.Cursor; // Lưu con trỏ chuột ban đầu
            try
            {
                foreach (Control c in controlsToLock) c.Enabled = false; // Khóa nút chống double-click khi đang gọi DB
                owner.Cursor = Cursors.WaitCursor; // Hiện đồng hồ cát báo đang tải
                await action(); // Thực thi tác vụ async
            }
            catch (Exception ex) when (!owner.IsDisposed && owner.IsHandleCreated) // Bắt lỗi khi Form vẫn còn sống
            {
                string msg = ex.InnerException != null ? $"{ex.Message}\nChi tiết: {ex.InnerException.Message}" : ex.Message; // Kèm lỗi gốc SQL nếu có
                UiTheme.Msg(owner, $"Không thể hoàn thành thao tác:\n{msg}", "Thông báo lỗi", MessageBoxIcon.Error);
            }
            finally
            {
                if (!owner.IsDisposed) owner.Cursor = prevCursor; // Trả lại con trỏ bình thường
                for (int i = 0; i < controlsToLock.Length; i++)
                    if (!controlsToLock[i].IsDisposed) controlsToLock[i].Enabled = prevEnabled[i]; // Mở khóa lại các nút
            }
        }
        finally
        {
            gate.Release(); // Luôn nhả khóa SemaphoreSlim để tránh deadlock Form
        }
    }

    public static bool IsInDesignMode(Control control) => // Tránh chạy truy vấn DB khi mở Form trong Visual Studio Designer
        LicenseManager.UsageMode == LicenseUsageMode.Designtime || control.Site?.DesignMode == true;
}
