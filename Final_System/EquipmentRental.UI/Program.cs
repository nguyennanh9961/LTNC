using System.Configuration;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.Business.Services;
using EquipmentRental.DataAccess.DAOs;
using EquipmentRental.DataAccess.Data;
using EquipmentRental.DataAccess.Interfaces;
using EquipmentRental.UI.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EquipmentRental.UI;

internal static class Program
{
    /// <summary>
    /// Điểm khởi chạy ứng dụng & Composition Root cho Dependency Injection (Microsoft.Extensions.DependencyInjection).
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        Application.ThreadException += (_, args) =>
        {
            MessageBox.Show(
                $"Đã xảy ra lỗi không mong muốn trên giao diện:\n{args.Exception.Message}",
                "Lỗi hệ thống",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        };

        var services = new ServiceCollection();
        ConfigureServices(services);

        using ServiceProvider serviceProvider = services.BuildServiceProvider();
        using IServiceScope rootScope = serviceProvider.CreateScope();

        frmMain mainForm = rootScope.ServiceProvider.GetRequiredService<frmMain>();
        Application.Run(mainForm);
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["EquipmentRentalDB"]?.ConnectionString
            ?? "Server=localhost,1433;Database=EquipmentRentalDB;User Id=sa;Password=Password123!;TrustServerCertificate=True;MultipleActiveResultSets=True";

        // 1. Đăng ký DbContext & UnitOfWork (Scoped theo từng phiên/Form con)
        services.AddDbContext<RentalDbContext>(
            options => options.UseSqlServer(connectionString),
            ServiceLifetime.Scoped);

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // 2. Đăng ký tầng DataAccess (6 cặp Interface/DAO)
        services.AddScoped<ICategoryDAO, CategoryDAO>();
        services.AddScoped<IEquipmentDAO, EquipmentDAO>();
        services.AddScoped<ICustomerDAO, CustomerDAO>();
        services.AddScoped<IRentalOrderDAO, RentalOrderDAO>();
        services.AddScoped<IRentalOrderDetailDAO, RentalOrderDetailDAO>();
        services.AddScoped<IPaymentDAO, PaymentDAO>();

        // 3. Đăng ký tầng Business (6 cặp Interface/Service)
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IEquipmentService, EquipmentService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IRentalService, RentalService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IReportService, ReportService>();

        // 4. Đăng ký tầng UI (6 Forms)
        services.AddTransient<frmMain>();
        services.AddTransient<frmEquipment>();
        services.AddTransient<frmCustomer>();
        services.AddTransient<frmCreateRental>();
        services.AddTransient<frmReturnRental>();
        services.AddTransient<frmReport>();
    }
}
