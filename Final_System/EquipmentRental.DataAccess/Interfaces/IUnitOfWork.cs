namespace EquipmentRental.DataAccess.Interfaces;

/// <summary>
/// Quản lý giao dịch (Transaction) và lưu thay đổi đồng bộ trên cùng một RentalDbContext.
/// </summary>
public interface IUnitOfWork : IAsyncDisposable, IDisposable
{
    bool HasActiveTransaction { get; }

    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    Task CommitAsync(CancellationToken cancellationToken = default);

    Task RollbackAsync(CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
