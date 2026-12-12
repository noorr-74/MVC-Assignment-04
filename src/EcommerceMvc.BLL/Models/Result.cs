namespace EcommerceMvc.BLL.Models;

public enum ErrorKind { None, NotFound, Conflict, Validation }

/// <summary>Outcome of a service call: either success, or a failure with a message the UI can show.</summary>
public class Result
{
    public bool Succeeded { get; protected init; }
    public string? Error { get; protected init; }
    public ErrorKind Kind { get; protected init; }

    /// <summary>For failures that belong to one input field (so the UI can highlight it).</summary>
    public string? Field { get; protected init; }

    public static Result Success() => new() { Succeeded = true };
    public static Result Fail(ErrorKind kind, string error, string? field = null)
        => new() { Kind = kind, Error = error, Field = field };
}

public sealed class Result<T> : Result
{
    public T? Value { get; private init; }

    public static Result<T> Success(T value) => new() { Succeeded = true, Value = value };
    public new static Result<T> Fail(ErrorKind kind, string error, string? field = null)
        => new() { Kind = kind, Error = error, Field = field };
}
