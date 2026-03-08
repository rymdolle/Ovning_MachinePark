namespace MachinePark.Application.Common;

public enum ServiceError
{
    NotFound,
    Conflict,
}

public class ServiceResult
{
    public bool IsSuccess { get; private init; }
    public ServiceError? Error { get; private init; }

    public static ServiceResult Success() => new() { IsSuccess = true };
    public static ServiceResult Fail(ServiceError error) => new() { IsSuccess = false, Error = error };

    public static ServiceResult<T> Success<T>(T value) => new() { IsSuccess = true, Value = value };
    public static ServiceResult<T> Fail<T>(ServiceError error) => new() { IsSuccess = false, Error = error };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Value { get; init; }
}
