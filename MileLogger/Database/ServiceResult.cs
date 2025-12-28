namespace MileLogger.Database;

public record ServiceResult
{
    public bool Success { get; private set; }

    public string? Error { get; private set; }

    private ServiceResult(bool success, string? error = null)
    {
        Success = success;
        Error = error;
    }

    public static ServiceResult SuccessResult() => new(true);

    public static ServiceResult Fail(string error) => new(false, error);

    public override string ToString()
    {
        return Success
        ? $"Success"
        : $"Fail: {Error}";
    }
}