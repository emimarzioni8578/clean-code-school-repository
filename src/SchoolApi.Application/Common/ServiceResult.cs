namespace SchoolApi.Application.Common;

public class ServiceResult
{
    private ServiceResult(bool isSuccess, ServiceError? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }
    public ServiceError? Error { get; }

    public static ServiceResult Success() => new(true, null);

    public static ServiceResult Validation(string message) =>
        new(false, new ServiceError(ServiceErrorType.Validation, message));

    public static ServiceResult NotFound(string message) =>
        new(false, new ServiceError(ServiceErrorType.NotFound, message));

    public static ServiceResult Conflict(string message) =>
        new(false, new ServiceError(ServiceErrorType.Conflict, message));
}

public sealed class ServiceResult<T>
{
    private ServiceResult(bool isSuccess, T? value, ServiceError? error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    public bool IsSuccess { get; }
    public T? Value { get; }
    public ServiceError? Error { get; }

    public static ServiceResult<T> Success(T value) => new(true, value, null);

    public static ServiceResult<T> Validation(string message) =>
        new(false, default, new ServiceError(ServiceErrorType.Validation, message));

    public static ServiceResult<T> NotFound(string message) =>
        new(false, default, new ServiceError(ServiceErrorType.NotFound, message));

    public static ServiceResult<T> Conflict(string message) =>
        new(false, default, new ServiceError(ServiceErrorType.Conflict, message));
}
