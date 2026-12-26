// [DATAACCESS] [TRANSACTION] [ASYNC] Hợp đồng điều phối Transaction dùng chung 1 RentalDbContext
namespace EquipmentRental.DataAccess.Interfaces;

public interface IUnitOfWork : IAsyncDisposable, IDisposable
{
    Task BeginTransactionAsync(CancellationToken ct = default); // Bắt đầu giao dịch SQL (Transaction)
    Task CommitAsync(CancellationToken ct = default); // Lưu thay đổi và xác nhận Transaction (lỗi tự Rollback)
    Task RollbackAsync(CancellationToken ct = default); // Hoàn tác toàn bộ thay đổi khi có lỗi
}
