namespace MVCGymProject.BLL.Common;

/// <summary>
/// Outcome of a business operation. Services never throw for rule violations,
/// they return a failed result carrying the message the user should see.
/// </summary>
public class Result
{
    public bool IsSuccess { get; }
    public string? Error { get; }

    protected Result(bool isSuccess, string? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new(true, null);

    public static Result Failure(string error) => new(false, error);
}
