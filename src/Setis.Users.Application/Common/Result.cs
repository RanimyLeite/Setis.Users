namespace Setis.Users.Application.Common;

/// <summary>
/// Result pattern para encapsular sucesso/falha sem lançar exceções na camada de aplicação.
/// </summary>
public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? Error { get; }
    public int StatusCode { get; }

    private Result(bool isSuccess, T? value, string? error, int statusCode)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
        StatusCode = statusCode;
    }

    public static Result<T> Success(T value, int statusCode = 200) =>
        new(true, value, null, statusCode);

    public static Result<T> Failure(string error, int statusCode) =>
        new(false, default, error, statusCode);
}
