using AgendaClinic.Domain.Scheduling;
using FluentAssertions;

namespace AgendaClinic.Domain.Tests;

public class TimeRangeTests
{
    private static TimeRange Range(int h1, int m1, int h2, int m2) =>
        new(new DateTime(2026, 12, 7, h1, m1, 0), new DateTime(2026, 12, 7, h2, m2, 0));

    [Theory]
    [InlineData(9, 0, 10, 0, 9, 30, 10, 30, true)]   // partial overlap (classic 9:00–10:00 vs 9:30–10:30)
    [InlineData(9, 0, 10, 0, 8, 30, 9, 30, true)]    // overlap at the start
    [InlineData(9, 0, 12, 0, 10, 0, 11, 0, true)]    // contained
    [InlineData(9, 0, 10, 0, 9, 0, 10, 0, true)]     // identical
    [InlineData(9, 0, 10, 0, 10, 0, 11, 0, false)]   // adjacent after
    [InlineData(9, 0, 10, 0, 8, 0, 9, 0, false)]     // adjacent before
    [InlineData(9, 0, 10, 0, 14, 0, 15, 0, false)]   // disjoint
    public void Overlaps_UsesHalfOpenIntervals(int aH1, int aM1, int aH2, int aM2, int bH1, int bM1, int bH2, int bM2, bool expected)
    {
        var a = Range(aH1, aM1, aH2, aM2);
        var b = Range(bH1, bM1, bH2, bM2);

        a.Overlaps(b).Should().Be(expected);
        b.Overlaps(a).Should().Be(expected, "overlap is symmetric");
    }

    [Fact]
    public void Constructor_RejectsEndBeforeStart()
    {
        var act = () => Range(10, 0, 9, 0);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Duration_IsEndMinusStart()
    {
        Range(9, 0, 10, 30).Duration.Should().Be(TimeSpan.FromMinutes(90));
    }
}
