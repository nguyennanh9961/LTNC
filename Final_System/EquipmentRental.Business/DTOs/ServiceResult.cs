// [BUSINESS] Đối tượng kết quả chuẩn hóa trả từ Business -> UI (thay thế MessageBox trong tầng nghiệp vụ)
namespace EquipmentRental.Business.DTOs;

public class ServiceResult // Kết quả cho các thao tác không cần trả dữ liệu (VD: Delete)
{
    public bool Success { get; init; } // true = thành công, false = lỗi nghiệp vụ/validation
    public string Message { get; init; } = ""; // Thông báo tiếng Việt hiển thị cho người dùng
    public Dictionary<string, string> FieldErrors { get; init; } = new(StringComparer.OrdinalIgnoreCase); // Map <tên trường, thông báo lỗi> để gắn ErrorProvider

    public static ServiceResult Ok(string message = "Thao tác thành công.") => new() { Success = true, Message = message }; // Tạo kết quả thành công
    public static ServiceResult Fail(string message, Dictionary<string, string>? fieldErrors = null) => // Tạo kết quả lỗi (kèm nhiều lỗi từng trường nếu có)
        new() { Message = message, FieldErrors = fieldErrors ?? new(StringComparer.OrdinalIgnoreCase) };
    public static ServiceResult FailField(string field, string error) => // Tạo kết quả lỗi nhanh cho đúng 1 trường
        Fail(error, new(StringComparer.OrdinalIgnoreCase) { [field] = error });
}

public class ServiceResult<T> : ServiceResult // Kết quả có kèm dữ liệu T (VD: Create/Update/Preview)
{
    public T? Data { get; init; } // Dữ liệu trả về khi Success = true

    public static ServiceResult<T> Ok(T data, string message = "Thao tác thành công.") => // Thành công kèm dữ liệu
        new() { Success = true, Data = data, Message = message };
    public new static ServiceResult<T> Fail(string message, Dictionary<string, string>? fieldErrors = null) => // Thất bại kèm lỗi
        new() { Message = message, FieldErrors = fieldErrors ?? new(StringComparer.OrdinalIgnoreCase) };
    public new static ServiceResult<T> FailField(string field, string error) => // Thất bại 1 trường cụ thể
        Fail(error, new(StringComparer.OrdinalIgnoreCase) { [field] = error });
}
