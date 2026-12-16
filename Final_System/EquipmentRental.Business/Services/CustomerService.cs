using System.Text.RegularExpressions;
using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;

namespace EquipmentRental.Business.Services;

public class CustomerService : ICustomerService
{
    private static readonly Regex DigitsRegex = new(@"^\d{9,15}$", RegexOptions.Compiled);

    private readonly ICustomerDAO _customerDao;

    public CustomerService(ICustomerDAO customerDao)
    {
        _customerDao = customerDao;
    }

    public async Task<List<CustomerDto>> GetAllAsync(string? keyword = null)
    {
        List<Customer> customers = await _customerDao.GetAllAsync(keyword);
        return customers.Select(c => new CustomerDto
        {
            CustomerId = c.CustomerId,
            FullName = c.FullName,
            Phone = c.Phone,
            IdentityCard = c.IdentityCard,
            Address = c.Address,
            CreatedAt = c.CreatedAt,
            TotalOrders = c.RentalOrders.Count,
            ActiveOrders = c.RentalOrders.Count(o => o.Status != "Đã trả")
        }).ToList();
    }

    public async Task<List<CustomerRentalHistoryDto>> GetCustomerRentalHistoryAsync(int customerId)
    {
        List<RentalOrder> orders = await _customerDao.GetRentalHistoryAsync(customerId);
        DateTime today = DateTime.Today;

        return orders.Select(o =>
        {
            string displayStatus = o.Status != "Đã trả" && o.ExpectedReturnDate.Date < today
                ? "Quá hạn"
                : o.Status;

            string summary = string.Join(", ",
                o.RentalOrderDetails.Select(d => $"{d.Equipment?.Name ?? "Thiết bị"} x{d.Quantity}"));

            return new CustomerRentalHistoryDto
            {
                RentalOrderId = o.RentalOrderId,
                OrderCode = o.OrderCode,
                RentDate = o.RentDate,
                ExpectedReturnDate = o.ExpectedReturnDate,
                ActualReturnDate = o.ActualReturnDate,
                EquipmentSummary = summary,
                TotalItems = o.RentalOrderDetails.Sum(d => d.Quantity),
                TotalDeposit = o.TotalDeposit,
                TotalAmount = o.TotalAmount,
                Status = displayStatus
            };
        }).ToList();
    }

    public async Task<ServiceResult<CustomerDto>> CreateAsync(CustomerDto dto)
    {
        Dictionary<string, string> errors = await ValidateCustomerAsync(dto, isUpdate: false);
        if (errors.Count > 0)
        {
            return ServiceResult<CustomerDto>.Fail(errors.Values.First(), errors);
        }

        var entity = new Customer
        {
            FullName = dto.FullName.Trim(),
            Phone = dto.Phone.Trim(),
            IdentityCard = dto.IdentityCard.Trim(),
            Address = string.IsNullOrWhiteSpace(dto.Address) ? null : dto.Address.Trim(),
            CreatedAt = DateTime.Now
        };

        await _customerDao.AddAsync(entity);
        await _customerDao.SaveChangesAsync();

        dto.CustomerId = entity.CustomerId;
        dto.FullName = entity.FullName;
        dto.Phone = entity.Phone;
        dto.IdentityCard = entity.IdentityCard;
        dto.Address = entity.Address;
        dto.CreatedAt = entity.CreatedAt;

        return ServiceResult<CustomerDto>.Ok(dto, "Thêm khách hàng thành công.");
    }

    public async Task<ServiceResult<CustomerDto>> UpdateAsync(CustomerDto dto)
    {
        Customer? existing = await _customerDao.GetByIdAsync(dto.CustomerId);
        if (existing == null)
        {
            return ServiceResult<CustomerDto>.Fail("Không tìm thấy khách hàng cần cập nhật.");
        }

        Dictionary<string, string> errors = await ValidateCustomerAsync(dto, isUpdate: true);
        if (errors.Count > 0)
        {
            return ServiceResult<CustomerDto>.Fail(errors.Values.First(), errors);
        }

        existing.FullName = dto.FullName.Trim();
        existing.Phone = dto.Phone.Trim();
        existing.IdentityCard = dto.IdentityCard.Trim();
        existing.Address = string.IsNullOrWhiteSpace(dto.Address) ? null : dto.Address.Trim();

        _customerDao.Update(existing);
        await _customerDao.SaveChangesAsync();

        dto.FullName = existing.FullName;
        dto.Phone = existing.Phone;
        dto.IdentityCard = existing.IdentityCard;
        dto.Address = existing.Address;
        dto.CreatedAt = existing.CreatedAt;

        return ServiceResult<CustomerDto>.Ok(dto, "Cập nhật thông tin khách hàng thành công.");
    }

    public async Task<ServiceResult> DeleteAsync(int customerId)
    {
        Customer? existing = await _customerDao.GetByIdAsync(customerId);
        if (existing == null)
        {
            return ServiceResult.Fail("Không tìm thấy khách hàng cần xóa.");
        }

        if (await _customerDao.HasRentalOrdersAsync(customerId))
        {
            return ServiceResult.Fail("Không thể xóa khách hàng đã có lịch sử phiếu thuê.");
        }

        _customerDao.Delete(existing);
        await _customerDao.SaveChangesAsync();
        return ServiceResult.Ok("Đã xóa khách hàng thành công.");
    }

    private async Task<Dictionary<string, string>> ValidateCustomerAsync(CustomerDto dto, bool isUpdate)
    {
        var errors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        string fullName = (dto.FullName ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(fullName))
        {
            errors["FullName"] = "Họ tên khách hàng không được để trống.";
        }
        else if (fullName.Length > 120)
        {
            errors["FullName"] = "Họ tên tối đa 120 ký tự.";
        }

        string phone = (dto.Phone ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(phone))
        {
            errors["Phone"] = "Số điện thoại không được để trống.";
        }
        else if (!DigitsRegex.IsMatch(phone))
        {
            errors["Phone"] = "Số điện thoại phải gồm 9–15 chữ số.";
        }
        else if (await _customerDao.ExistsByPhoneAsync(phone, isUpdate ? dto.CustomerId : null))
        {
            errors["Phone"] = "Số điện thoại đã được đăng ký cho khách hàng khác.";
        }

        string idCard = (dto.IdentityCard ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(idCard))
        {
            errors["IdentityCard"] = "Số CCCD/CMND không được để trống.";
        }
        else if (!DigitsRegex.IsMatch(idCard))
        {
            errors["IdentityCard"] = "Số CCCD/CMND phải gồm 9–15 chữ số.";
        }
        else if (await _customerDao.ExistsByIdentityCardAsync(idCard, isUpdate ? dto.CustomerId : null))
        {
            errors["IdentityCard"] = "Số CCCD/CMND đã tồn tại trong hệ thống.";
        }

        return errors;
    }
}
