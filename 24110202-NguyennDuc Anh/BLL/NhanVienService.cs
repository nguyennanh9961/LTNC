using System.Globalization;
using System.Text.RegularExpressions;
using DAL;
using Entity;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace BLL;

public class BusinessException : Exception
{
    public BusinessException(string message) : base(message) { }
    public BusinessException(string message, Exception inner) : base(message, inner) { }
}

public class NhanVienService
{
    private readonly INhanVienRepository repository;
    public NhanVienService() : this(new NhanVienRepository()) { }
    public NhanVienService(INhanVienRepository repository) => this.repository = repository;

    private static T Execute<T>(Func<T> action)
    {
        try { return action(); }
        catch (BusinessException) { throw; }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { Number: 1062 })
        { throw new BusinessException("Mã nhân viên đã tồn tại.", ex); }
        catch (DbUpdateConcurrencyException ex)
        { throw new BusinessException("Dữ liệu đã thay đổi. Hãy nạp lại danh sách và thử lại.", ex); }
        catch (DbUpdateException ex)
        { throw new BusinessException("Không lưu được dữ liệu. Kiểm tra kết nối và phòng ban, rồi thử lại.", ex); }
        catch (MySqlException ex)
        { throw new BusinessException("Không truy cập được MySQL. Kiểm tra dịch vụ, tài khoản và App.config. " + ex.Message, ex); }
        catch (InvalidOperationException ex)
        { throw new BusinessException(ex.Message, ex); }
    }

    private static void Execute(Action action) => Execute(() => { action(); return true; });
    public void Initialize() => Execute(repository.Initialize);
    public List<PhongBan> GetDepartments() => Execute(repository.GetDepartments);
    public List<NhanVienRow> GetEmployees(string? keyword = null) => Execute(() => repository.GetEmployees(keyword?.Trim()));

    private NhanVien Validate(NhanVienInput input)
    {
        string id = input.MaNV.Trim(), name = input.HoTen.Trim(), address = input.DiaChi.Trim();
        if (id.Length == 0) throw new BusinessException("Mã nhân viên không được để trống.");
        if (id.Length > 20) throw new BusinessException("Mã nhân viên tối đa 20 ký tự.");
        if (name.Length == 0) throw new BusinessException("Họ tên không được để trống.");
        if (name.Length > 100) throw new BusinessException("Họ tên tối đa 100 ký tự.");
        if (string.IsNullOrWhiteSpace(input.MaPB)) throw new BusinessException("Vui lòng chọn phòng ban.");
        if (input.MaPB.Length > 10 || !repository.DepartmentExists(input.MaPB))
            throw new BusinessException("Phòng ban không hợp lệ.");
        if (input.NgaySinh.Date > DateTime.Today) throw new BusinessException("Ngày sinh không được lớn hơn ngày hiện tại.");
        if (address.Length > 200) throw new BusinessException("Địa chỉ tối đa 200 ký tự.");
        var salary = input.Luong.Trim();
        if (!Regex.IsMatch(salary, @"^(?:\d+|\d{1,3}(?:\.\d{3})+)(?:,\d{1,2})?$") ||
            !decimal.TryParse(salary, NumberStyles.Number, CultureInfo.GetCultureInfo("vi-VN"), out var amount) ||
            amount <= 0 || amount > 9999999999999999.99m)
            throw new BusinessException("Lương phải là số lớn hơn 0, tối đa 16 chữ số nguyên và 2 chữ số thập phân (ví dụ: 8.500.000 hoặc 8500000,50).");
        return new NhanVien { MaNV = id, HoTen = name, GioiTinh = input.GioiTinh,
            NgaySinh = input.NgaySinh.Date, DiaChi = address.Length == 0 ? null : address,
            Luong = amount, MaPB = input.MaPB };
    }

    public void Add(NhanVienInput input) => Execute(() =>
    {
        var employee = Validate(input);
        if (repository.EmployeeExists(employee.MaNV)) throw new BusinessException("Mã nhân viên đã tồn tại.");
        repository.Add(employee);
    });

    public void Update(string originalId, NhanVienInput input) => Execute(() =>
    {
        if (input.MaNV.Trim() != originalId) throw new BusinessException("Không được thay đổi mã nhân viên khi sửa.");
        var employee = Validate(input);
        if (!repository.EmployeeExists(originalId)) throw new BusinessException("Nhân viên không còn tồn tại.");
        repository.Update(employee);
    });

    public void Delete(string id) => Execute(() =>
    {
        if (string.IsNullOrWhiteSpace(id)) throw new BusinessException("Vui lòng chọn nhân viên cần xóa.");
        repository.Delete(id.Trim());
    });
}
