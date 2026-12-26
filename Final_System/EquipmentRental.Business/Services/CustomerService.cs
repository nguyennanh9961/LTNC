// [BUSINESS] [VALIDATION] [ASYNC] [CN3] Xử lý nghiệp vụ CRUD Khách hàng & xem lịch sử thuê đa bảng
using System.Text.RegularExpressions;
using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;

namespace EquipmentRental.Business.Services;

public class CustomerService(ICustomerDAO customerDao) : ICustomerService // Nhận DAO từ DI [DI]
{
    private static readonly Regex DigitsRegex = new(@"^\d{9,15}$", RegexOptions.Compiled); // Regex chỉ cho phép 9–15 chữ số (SĐT & CCCD)

    // --- Lấy danh sách khách hàng kèm số đơn tổng / đang thuê ---
    public async Task<List<CustomerDto>> GetAllAsync(string? keyword = null) =>
        (await customerDao.GetAllAsync(keyword)).Select(c => new CustomerDto
        {
            CustomerId = c.CustomerId,
            FullName = c.FullName,
            Phone = c.Phone,
            IdentityCard = c.IdentityCard,
            Address = c.Address,
            CreatedAt = c.CreatedAt,
            TotalOrders = c.RentalOrders.Count, // Tổng số đơn khách đã từng thuê
            ActiveOrders = c.RentalOrders.Count(o => o.Status != "Đã trả") // Số đơn khách còn giữ thiết bị
        }).ToList();

    // --- Lấy lịch sử thuê nối 4 bảng (Customers -> RentalOrders -> Details -> Equipments) ---
    public async Task<List<CustomerRentalHistoryDto>> GetCustomerRentalHistoryAsync(int customerId)
    {
        DateTime today = DateTime.Today; // Mốc xét trạng thái "Quá hạn"
        return (await customerDao.GetRentalHistoryAsync(customerId)).Select(o => new CustomerRentalHistoryDto
        {
            RentalOrderId = o.RentalOrderId,
            OrderCode = o.OrderCode,
            RentDate = o.RentDate,
            ExpectedReturnDate = o.ExpectedReturnDate,
            ActualReturnDate = o.ActualReturnDate,
            EquipmentSummary = string.Join(", ", o.RentalOrderDetails.Select(d => $"{d.Equipment?.Name ?? "Thiết bị"} x{d.Quantity}")), // Ghép tên & SL thiết bị
            TotalItems = o.RentalOrderDetails.Sum(d => d.Quantity), // Tổng số cái thuê trong đơn
            TotalDeposit = o.TotalDeposit,
            TotalAmount = o.TotalAmount,
            Status = o.Status != "Đã trả" && o.ExpectedReturnDate.Date < today ? "Quá hạn" : o.Status // Tự suy "Quá hạn" nếu quá ngày hẹn
        }).ToList();
    }

    // --- Thêm khách hàng mới ---
    public async Task<ServiceResult<CustomerDto>> CreateAsync(CustomerDto dto)
    {
        var errors = await ValidateAsync(dto, null); // Validate toàn bộ trường
        if (errors.Count > 0) return ServiceResult<CustomerDto>.Fail(errors.Values.First(), errors); // Trả lỗi đầu tiên + map FieldErrors

        var entity = new Customer
        {
            FullName = dto.FullName.Trim(),
            Phone = dto.Phone.Trim(),
            IdentityCard = dto.IdentityCard.Trim(),
            Address = string.IsNullOrWhiteSpace(dto.Address) ? null : dto.Address.Trim(),
            CreatedAt = DateTime.Now // Gán ngày tạo hồ sơ
        };
        await customerDao.AddAsync(entity); // Đưa vào ChangeTracker
        await customerDao.SaveChangesAsync(); // Lưu xuống SQL Server

        dto.CustomerId = entity.CustomerId; // Cập nhật ID mới sinh
        ApplyEntity(dto, entity); // Đồng bộ dữ liệu đã trim về DTO
        return ServiceResult<CustomerDto>.Ok(dto, "Thêm khách hàng thành công.");
    }

    // --- Cập nhật thông tin khách hàng ---
    public async Task<ServiceResult<CustomerDto>> UpdateAsync(CustomerDto dto)
    {
        Customer? existing = await customerDao.GetByIdAsync(dto.CustomerId); // Tìm khách đang sửa (có tracking)
        if (existing == null) return ServiceResult<CustomerDto>.Fail("Không tìm thấy khách hàng cần cập nhật.");

        var errors = await ValidateAsync(dto, dto.CustomerId); // Validate (excludeId để không tự báo trùng chính mình)
        if (errors.Count > 0) return ServiceResult<CustomerDto>.Fail(errors.Values.First(), errors);

        existing.FullName = dto.FullName.Trim();
        existing.Phone = dto.Phone.Trim();
        existing.IdentityCard = dto.IdentityCard.Trim();
        existing.Address = string.IsNullOrWhiteSpace(dto.Address) ? null : dto.Address.Trim();
        customerDao.Update(existing); // Đánh dấu sửa
        await customerDao.SaveChangesAsync(); // Lưu xuống SQL Server

        ApplyEntity(dto, existing); // Đồng bộ lại DTO
        return ServiceResult<CustomerDto>.Ok(dto, "Cập nhật thông tin khách hàng thành công.");
    }

    // --- Xóa khách hàng (chặn nếu đã có lịch sử thuê) ---
    public async Task<ServiceResult> DeleteAsync(int customerId)
    {
        Customer? existing = await customerDao.GetByIdAsync(customerId);
        if (existing == null) return ServiceResult.Fail("Không tìm thấy khách hàng cần xóa.");
        if (await customerDao.HasRentalOrdersAsync(customerId)) // Bảo vệ lịch sử giao dịch
            return ServiceResult.Fail("Không thể xóa khách hàng đã có lịch sử phiếu thuê.");

        customerDao.Delete(existing); // Đánh dấu xóa
        await customerDao.SaveChangesAsync(); // Thực thi DELETE
        return ServiceResult.Ok("Đã xóa khách hàng thành công.");
    }

    // --- [VALIDATION] Kiểm tra Họ tên, Regex & trùng SĐT/CCCD ---
    private async Task<Dictionary<string, string>> ValidateAsync(CustomerDto dto, int? excludeId)
    {
        var errors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); // Chứa lỗi theo từng ô nhập
        string name = (dto.FullName ?? "").Trim(), phone = (dto.Phone ?? "").Trim(), idCard = (dto.IdentityCard ?? "").Trim();

        if (name.Length == 0) errors["FullName"] = "Họ tên khách hàng không được để trống.";
        else if (name.Length > 120) errors["FullName"] = "Họ tên tối đa 120 ký tự.";

        if (phone.Length == 0) errors["Phone"] = "Số điện thoại không được để trống.";
        else if (!DigitsRegex.IsMatch(phone)) errors["Phone"] = "Số điện thoại phải gồm 9–15 chữ số.";
        else if (await customerDao.ExistsByPhoneAsync(phone, excludeId)) errors["Phone"] = "Số điện thoại đã được đăng ký cho khách hàng khác.";

        if (idCard.Length == 0) errors["IdentityCard"] = "Số CCCD/CMND không được để trống.";
        else if (!DigitsRegex.IsMatch(idCard)) errors["IdentityCard"] = "Số CCCD/CMND phải gồm 9–15 chữ số.";
        else if (await customerDao.ExistsByIdentityCardAsync(idCard, excludeId)) errors["IdentityCard"] = "Số CCCD/CMND đã tồn tại trong hệ thống.";

        return errors;
    }

    private static void ApplyEntity(CustomerDto dto, Customer e) // Đồng bộ giá trị chuẩn hóa từ Entity -> DTO
    {
        dto.FullName = e.FullName; dto.Phone = e.Phone; dto.IdentityCard = e.IdentityCard; dto.Address = e.Address; dto.CreatedAt = e.CreatedAt;
    }
}
