namespace Milestone05_WebAPI.Services;

public enum OperationStatus
{
    Success,
    NotFound,
    Forbidden,
    Invalid
}

public class OperationResult<T>
{
    public OperationStatus Status { get; }
    public T? Value { get; }

    public OperationResult(OperationStatus status, T? value = default)
    {
        Status = status;
        Value = value;
    }
}
