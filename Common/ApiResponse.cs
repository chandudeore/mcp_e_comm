// Common/ApiResponse.cs
namespace EcommerceApi.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; } = true;
    public string Message { get; set; } = "Success";
    public T? Data { get; set; }
    public object? Meta { get; set; }

    public static ApiResponse<T> Ok(T data, string message = "Success", object? meta = null) =>
        new() { Success = true, Message = message, Data = data, Meta = meta };

    public static ApiResponse<T> Fail(string message, object? details = null) =>
        new() { Success = false, Message = message, Meta = details };
}
