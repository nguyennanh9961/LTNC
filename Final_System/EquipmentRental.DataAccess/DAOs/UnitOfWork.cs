// [DATAACCESS] [TRANSACTION] [ASYNC] Triển khai UnitOfWork bọc IDbContextTransaction trên cùng 1 RentalDbContext
using EquipmentRental.DataAccess.Data;
using EquipmentRental.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace EquipmentRental.DataAccess.DAOs;

public class UnitOfWork(RentalDbContext db) : IUnitOfWork // C# 12 primary constructor nhận RentalDbContext từ DI [DI]
{
    private IDbContextTransaction? _tx; // Giao dịch SQL đang mở (null nếu chưa mở)

    public async Task BeginTransactionAsync(CancellationToken ct = default) => // Mở Transaction mới nếu chưa có
        _tx ??= await db.Database.BeginTransactionAsync(ct);

    public async Task CommitAsync(CancellationToken ct = default)
    {
        if (_tx == null) throw new InvalidOperationException("Không có Transaction nào đang mở để Commit."); // Guard tránh commit sai
        try
        {
            await db.SaveChangesAsync(ct); // Đẩy toàn bộ thay đổi đa bảng xuống SQL trong cùng Transaction
            await _tx.CommitAsync(ct); // Chốt giao dịch thành công (dữ liệu chính thức lưu vào DB)
        }
        catch
        {
            await RollbackAsync(ct); // Có bất kỳ lỗi nào thì hoàn tác toàn bộ thay đổi
            throw; // Ném tiếp ngoại lệ để tầng Business bắt và trả ServiceResult.Fail
        }
        finally
        {
            await DisposeTxAsync(); // Giải phóng tài nguyên Transaction dù thành công hay thất bại
        }
    }

    public async Task RollbackAsync(CancellationToken ct = default)
    {
        if (_tx == null) return; // Không có giao dịch đang mở thì bỏ qua
        try { await _tx.RollbackAsync(ct); } // Hoàn tác tất cả lệnh SQL đã chạy trong giao dịch
        finally
        {
            await DisposeTxAsync(); // Đóng Transaction
            db.ChangeTracker.Clear(); // Xóa cache entity bẩn để lần thao tác lại trên cùng Form không bị lỗi state cũ
        }
    }

    private async Task DisposeTxAsync() // Helper dọn dẹp _tx bất đồng bộ
    {
        if (_tx == null) return;
        await _tx.DisposeAsync(); // Giải phóng connection transaction
        _tx = null; // Đặt lại về null
    }

    public void Dispose() { _tx?.Dispose(); _tx = null; GC.SuppressFinalize(this); } // Giải phóng đồng bộ (khi Scope đóng)
    public async ValueTask DisposeAsync() { await DisposeTxAsync(); GC.SuppressFinalize(this); } // Giải phóng bất đồng bộ
}
