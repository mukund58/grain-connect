namespace backend.Application.DTOs;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public object? Errors { get; set; }

    public static ApiResponse<T> SuccessResult(T data, string message = "Success") =>
        new() { Success = true, Message = message, Data = data, Errors = null };

    public static ApiResponse<T> FailureResult(string message, object? errors = null) =>
        new() { Success = false, Message = message, Data = default, Errors = errors };
}

public class ApiResponse : ApiResponse<object>
{
    public static ApiResponse SuccessResult(string message = "Success") =>
        new() { Success = true, Message = message, Data = null, Errors = null };

    public new static ApiResponse FailureResult(string message, object? errors = null) =>
        new() { Success = false, Message = message, Data = null, Errors = errors };
}
