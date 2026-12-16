namespace EquipmentRental.Business.DTOs;

/// <summary>
/// Kết quả chuẩn hóa trả về từ tầng Business cho tầng UI (không dùng MessageBox ở tầng Business).
/// </summary>
public class ServiceResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public Dictionary<string, string> FieldErrors { get; init; } = new(StringComparer.OrdinalIgnoreCase);

    public static ServiceResult Ok(string message = "Thao tác thành công.")
    {
        return new ServiceResult { Success = true, Message = message };
    }

    public static ServiceResult Fail(string message, Dictionary<string, string>? fieldErrors = null)
    {
        return new ServiceResult
        {
            Success = false,
            Message = message,
            FieldErrors = fieldErrors ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        };
    }

    public static ServiceResult FailField(string fieldName, string errorMessage)
    {
        return new ServiceResult
        {
            Success = false,
            Message = errorMessage,
            FieldErrors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [fieldName] = errorMessage
            }
        };
    }
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; init; }

    public static ServiceResult<T> Ok(T data, string message = "Thao tác thành công.")
    {
        return new ServiceResult<T> { Success = true, Data = data, Message = message };
    }

    public new static ServiceResult<T> Fail(string message, Dictionary<string, string>? fieldErrors = null)
    {
        return new ServiceResult<T>
        {
            Success = false,
            Message = message,
            FieldErrors = fieldErrors ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        };
    }

    public new static ServiceResult<T> FailField(string fieldName, string errorMessage)
    {
        return new ServiceResult<T>
        {
            Success = false,
            Message = errorMessage,
            FieldErrors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [fieldName] = errorMessage
            }
        };
    }
}
