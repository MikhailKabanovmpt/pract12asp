namespace OnlineStoreApi.Common;


public enum ResultStatus
{
    Success,
    NotFound,
    Invalid,
    Conflict,
    Unauthorized
}


public class ServiceResult
{
    protected ServiceResult(ResultStatus status, string? error)
    {
        Status = status;
        Error = error;
    }

    public ResultStatus Status { get; }
    public string? Error { get; }
    public bool IsSuccess => Status == ResultStatus.Success;

    public static ServiceResult Success() => new(ResultStatus.Success, null);
    public static ServiceResult NotFound(string? error = null) => new(ResultStatus.NotFound, error);
    public static ServiceResult Invalid(string error) => new(ResultStatus.Invalid, error);
    public static ServiceResult Conflict(string error) => new(ResultStatus.Conflict, error);
    public static ServiceResult Unauthorized(string error) => new(ResultStatus.Unauthorized, error);
}


public class ServiceResult<T> : ServiceResult
{
    private ServiceResult(ResultStatus status, string? error, T? value) : base(status, error)
    {
        Value = value;
    }

    public T? Value { get; }

    public static ServiceResult<T> Success(T value) => new(ResultStatus.Success, null, value);

   
    public static ServiceResult<T> Fail(ServiceResult failure) => new(failure.Status, failure.Error, default);
}
