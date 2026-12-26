// [DI] [UI] Điểm khởi chạy ứng dụng WinForms & Composition Root đăng ký Dependency Injection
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
    [STAThread] // Bắt buộc cho WinForms (Single-Threaded Apartment) để hộp thoại & clipboard hoạt động
    private static void Main()
    {
        ApplicationConfiguration.Initialize(); // Khởi tạo DPI High-mode, visual style & font mặc định .NET 8
        Application.ThreadException += (_, e) => // [EVENT] Bắt lỗi không mong muốn trên UI thread tránh crash app đột ngột
            MessageBox.Show($"Đã xảy ra lỗi không mong muốn trên giao diện:\n{e.Exception.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);

        var services = new ServiceCollection(); // [DI] Tạo container đăng ký các dependency
        ConfigureServices(services); // Đăng ký DbContext, DAO, Service, Form

        using var provider = services.BuildServiceProvider(); // Build ServiceProvider (dispose khi đóng app)
        using var rootScope = provider.CreateScope(); // [DI] Tạo scope gốc cho Form chính frmMain
        Application.Run(rootScope.ServiceProvider.GetRequiredService<frmMain>()); // Resolve frmMain qua DI và chạy vòng lặp UI
    }

    // --- [DI] Đăng ký toàn bộ dịch vụ theo vòng đời Scoped / Transient ---
    private static void ConfigureServices(IServiceCollection s)
    {
        string conn = ConfigurationManager.ConnectionStrings["EquipmentRentalDB"]?.ConnectionString ?? RentalDbContext.DefaultConnectionString; // Đọc chuỗi kết nối từ App.config
        s.AddDbContext<RentalDbContext>(o => o.UseSqlServer(conn), ServiceLifetime.Scoped); // Scoped: mỗi Form con có 1 DbContext riêng
        s.AddScoped<IUnitOfWork, UnitOfWork>(); // [TRANSACTION] Scoped: dùng chung DbContext với các DAO trong cùng Form

        // Đăng ký 6 cặp Interface / DAO (tầng DataAccess) — vòng đời Scoped
        s.AddScoped<ICategoryDAO, CategoryDAO>()
         .AddScoped<IEquipmentDAO, EquipmentDAO>()
         .AddScoped<ICustomerDAO, CustomerDAO>()
         .AddScoped<IRentalOrderDAO, RentalOrderDAO>()
         .AddScoped<IRentalOrderDetailDAO, RentalOrderDetailDAO>()
         .AddScoped<IPaymentDAO, PaymentDAO>();

        // Đăng ký 5 cặp Interface / Service (tầng Business) — vòng đời Scoped
        s.AddScoped<ICategoryService, CategoryService>()
         .AddScoped<IEquipmentService, EquipmentService>()
         .AddScoped<ICustomerService, CustomerService>()
         .AddScoped<IRentalService, RentalService>()
         .AddScoped<IReportService, ReportService>();

        // Đăng ký 6 Form (tầng UI) — Transient: mỗi lần mở tab sẽ tạo mới instance
        s.AddTransient<frmMain>()
         .AddTransient<frmEquipment>()
         .AddTransient<frmCustomer>()
         .AddTransient<frmCreateRental>()
         .AddTransient<frmReturnRental>()
         .AddTransient<frmReport>();
    }
}
