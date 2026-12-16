using System.Runtime.CompilerServices;

namespace EquipmentRental.UI.Helpers;

/// <summary>
/// Hỗ trợ thực thi async/await trên WinForms: tuần tự hóa truy vấn theo từng Form để tránh xung đột DbContext/DataReader,
/// đồng thời khóa nút bấm trong lúc truy vấn CSDL để tránh đơ giao diện và double-click.
/// </summary>
public static class AsyncUiHelper
{
    private static readonly ConditionalWeakTable<Form, SemaphoreSlim> FormLocks = new();

    public static async Task RunAsync(
        Form owner,
        Func<Task> action,
        params Control[] controlsToLock)
    {
        if (owner.IsDisposed)
        {
            return;
        }

        SemaphoreSlim gate = FormLocks.GetValue(owner, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync();

        try
        {
            if (owner.IsDisposed)
            {
                return;
            }

            bool[] previousEnabled = controlsToLock.Select(c => c.Enabled).ToArray();
            Cursor previousCursor = owner.Cursor;

            try
            {
                foreach (Control ctrl in controlsToLock)
                {
                    ctrl.Enabled = false;
                }

                owner.Cursor = Cursors.WaitCursor;
                await action();
            }
            catch (Exception ex)
            {
                if (owner.IsDisposed || !owner.IsHandleCreated)
                {
                    return;
                }

                string message = ex.InnerException != null
                    ? $"{ex.Message}\nChi tiết: {ex.InnerException.Message}"
                    : ex.Message;

                MessageBox.Show(
                    owner,
                    $"Không thể hoàn thành thao tác:\n{message}",
                    "Thông báo lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!owner.IsDisposed)
                {
                    owner.Cursor = previousCursor;
                }
                for (int i = 0; i < controlsToLock.Length; i++)
                {
                    if (!controlsToLock[i].IsDisposed)
                    {
                        controlsToLock[i].Enabled = previousEnabled[i];
                    }
                }
            }
        }
        finally
        {
            gate.Release();
        }
    }

    public static bool IsInDesignMode(Control control)
    {
        return System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime
               || (control.Site != null && control.Site.DesignMode);
    }
}
