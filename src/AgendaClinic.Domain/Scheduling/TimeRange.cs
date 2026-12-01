namespace AgendaClinic.Domain.Scheduling;

/// <summary>Half-open time interval [Start, End).</summary>
public readonly record struct TimeRange
{
    /// <summary>Creates a range; <paramref name="end"/> cannot be before <paramref name="start"/>.</summary>
    /// <exception cref="ArgumentException">When <paramref name="end"/> is before <paramref name="start"/>.</exception>
    public TimeRange(DateTime start, DateTime end)
    {
        if (end < start)
        {
            throw new ArgumentException("End cannot be before start.", nameof(end));
        }

        Start = start;
        End = end;
    }

    /// <summary>Inclusive start.</summary>
    public DateTime Start { get; }

    /// <summary>Exclusive end.</summary>
    public DateTime End { get; }

    /// <summary>Length of the interval.</summary>
    public TimeSpan Duration => End - Start;

    /// <summary>
    /// Two intervals overlap when <c>A.Start &lt; B.End &amp;&amp; B.Start &lt; A.End</c>.
    /// Adjacent intervals (one ends exactly when the other starts) do not overlap.
    /// </summary>
    public bool Overlaps(TimeRange other) => Start < other.End && other.Start < End;
}
