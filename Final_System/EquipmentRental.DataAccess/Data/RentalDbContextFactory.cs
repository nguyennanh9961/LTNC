using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EquipmentRental.DataAccess.Data;

/// <summary>
/// Design-time factory phục vụ công cụ EF Core Migrations (dotnet ef / Package Manager Console).
/// </summary>
public class RentalDbContextFactory : IDesignTimeDbContextFactory<RentalDbContext>
{
    public RentalDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<RentalDbContext>();
        optionsBuilder.UseSqlServer(
            "Server=localhost,1433;Database=EquipmentRentalDB;User Id=sa;Password=Password123!;TrustServerCertificate=True;MultipleActiveResultSets=True");

        return new RentalDbContext(optionsBuilder.Options);
    }
}
