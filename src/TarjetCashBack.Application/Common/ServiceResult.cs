namespace TarjetCashBack.Application.Common;

public class ServiceResult<T>
{
    public bool IsSuccess { get; private set; }
    public T? Data { get; private set; }
    public string? ErrorMessage { get; private set; }

    private ServiceResult() { }

    public static ServiceResult<T> Success(T data) =>
        new() { IsSuccess = true, Data = data };

    public static ServiceResult<T> Error(string message) =>
        new() { IsSuccess = false, ErrorMessage = message };
}

public class ServiceResult
{
    public bool IsSuccess { get; private set; }
    public string? ErrorMessage { get; private set; }

    private ServiceResult() { }

    public static ServiceResult Success() =>
        new() { IsSuccess = true };

    public static ServiceResult Error(string message) =>
        new() { IsSuccess = false, ErrorMessage = message };
}
