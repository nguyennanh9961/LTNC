// [DATAACCESS] [EF-CORE] Factory tạo RentalDbContext ở design-time (phục vụ lệnh dotnet ef migrations / database update)
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EquipmentRental.DataAccess.Data;

public class RentalDbContextFactory : IDesignTimeDbContextFactory<RentalDbContext>
{
    public RentalDbContext CreateDbContext(string[] args) => // Khởi tạo DbContext bằng chuỗi kết nối SQL Server mặc định
        new(new DbContextOptionsBuilder<RentalDbContext>().UseSqlServer(RentalDbContext.DefaultConnectionString).Options);
}
