using AgendaClinic.Contracts;

namespace AgendaClinic.Application.Common;

/// <summary>Outcome of a command.</summary>
public enum ResultStatus
{
    /// <summary>Done.</summary>
    Success,
    /// <summary>The resource does not exist or belongs to another clinic.</summary>
    NotFound,
    /// <summary>Invalid input (field errors).</summary>
    Invalid,
    /// <summary>The slot is not available.</summary>
    Conflict,
}

/// <summary>Result of a command with a value, field errors or a scheduling conflict.</summary>
public sealed class CommandResult<T>
{
    private CommandResult(ResultStatus status, T? value, IReadOnlyDictionary<string, string[]>? errors, ScheduleConflictResponse? conflict)
    {
        Status = status;
        Value = value;
        Errors = errors ?? new Dictionary<string, string[]>();
        Conflict = conflict;
    }

    /// <summary>Outcome.</summary>
    public ResultStatus Status { get; }
    /// <summary>Value when <see cref="Status"/> is <see cref="ResultStatus.Success"/>.</summary>
    public T? Value { get; }
    /// <summary>Field errors (Spanish) when <see cref="Status"/> is <see cref="ResultStatus.Invalid"/>.</summary>
    public IReadOnlyDictionary<string, string[]> Errors { get; }
    /// <summary>Conflict detail when <see cref="Status"/> is <see cref="ResultStatus.Conflict"/>.</summary>
    public ScheduleConflictResponse? Conflict { get; }

    /// <summary>Success.</summary>
    public static CommandResult<T> Ok(T value) => new(ResultStatus.Success, value, null, null);
    /// <summary>Not found.</summary>
    public static CommandResult<T> NotFound() => new(ResultStatus.NotFound, default, null, null);
    /// <summary>Invalid input with one field error.</summary>
    public static CommandResult<T> Invalid(string field, params string[] messages) =>
        new(ResultStatus.Invalid, default, new Dictionary<string, string[]> { [field] = messages }, null);
    /// <summary>Scheduling conflict.</summary>
    public static CommandResult<T> Conflicted(ScheduleConflictResponse conflict) => new(ResultStatus.Conflict, default, null, conflict);
}
