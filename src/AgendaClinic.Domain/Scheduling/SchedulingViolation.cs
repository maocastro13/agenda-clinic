using AgendaClinic.Domain.Enums;

namespace AgendaClinic.Domain.Scheduling;

/// <summary>A reason why a candidate appointment cannot be booked.</summary>
/// <param name="Code">Machine-readable reason.</param>
/// <param name="Message">User-facing message in Spanish.</param>
/// <param name="Conflict">The busy interval that causes the conflict, when there is one.</param>
public sealed record SchedulingViolation(ViolationCode Code, string Message, TimeRange? Conflict = null);
