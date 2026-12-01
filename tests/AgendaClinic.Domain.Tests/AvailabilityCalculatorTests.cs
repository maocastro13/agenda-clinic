using AgendaClinic.Domain.Scheduling;
using FluentAssertions;
using static AgendaClinic.Domain.Tests.AgendaBuilder;

namespace AgendaClinic.Domain.Tests;

public class AvailabilityCalculatorTests
{
    [Fact]
    public void EmptyMorning_OffersEveryQuarterHourThatFits()
    {
        var slots = AvailabilityCalculator.GetAvailableSlots(new AgendaBuilder().Build(), ClinicA, Consultation, Monday, Now);

        // 08:00 … 11:00 every 15 minutes = 13 slots.
        slots.Should().HaveCount(13);
        slots.First().Should().Be(At(8));
        slots.Last().Should().Be(At(11));
    }

    [Fact]
    public void BookedHour_IsRemovedFromSlots()
    {
        var agenda = new AgendaBuilder().WithAppointment(At(9), Consultation).Build();

        var slots = AvailabilityCalculator.GetAvailableSlots(agenda, ClinicA, Consultation, Monday, Now);

        slots.Should().Equal(At(8), At(10), At(10, 15), At(10, 30), At(10, 45), At(11));
    }

    [Fact]
    public void CustomStep_IsHonored()
    {
        var slots = AvailabilityCalculator.GetAvailableSlots(new AgendaBuilder().Build(), ClinicA, Consultation, Monday, Now, stepMinutes: 60);

        slots.Should().Equal(At(8), At(9), At(10), At(11));
    }

    [Fact]
    public void Today_OnlyOffersFutureSlots()
    {
        var today = DateOnly.FromDateTime(Now);
        var lateMorning = Now.AddHours(2); // 10:00

        var slots = AvailabilityCalculator.GetAvailableSlots(new AgendaBuilder().Build(), ClinicA, Consultation, today, lateMorning);

        slots.Should().Equal(At(10, 0, today), At(10, 15, today), At(10, 30, today), At(10, 45, today), At(11, 0, today));
    }

    [Fact]
    public void PastDayOrDayOff_HasNoSlots()
    {
        var agenda = new AgendaBuilder().Build();

        AvailabilityCalculator.GetAvailableSlots(agenda, ClinicA, Consultation, new DateOnly(2026, 11, 30), Now).Should().BeEmpty();
        AvailabilityCalculator.GetAvailableSlots(agenda, ClinicA, Consultation, new DateOnly(2026, 12, 6), Now).Should().BeEmpty();
    }

    [Fact]
    public void InvalidStep_Throws()
    {
        var act = () => AvailabilityCalculator.GetAvailableSlots(new AgendaBuilder().Build(), ClinicA, Consultation, Monday, Now, stepMinutes: 0);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void FindNextAvailable_ReturnsTheFirstFreeSlotAfterTheRequestedTime()
    {
        var agenda = new AgendaBuilder().WithAppointment(At(9), Consultation).Build();

        AvailabilityCalculator.FindNextAvailable(agenda, ClinicA, Consultation, At(9, 30), Now)
            .Should().Be(At(10));
    }

    [Fact]
    public void FindNextAvailable_JumpsToTheNextWorkingDayWhenTheDayIsFull()
    {
        var builder = new AgendaBuilder();
        for (var hour = 8; hour < 12; hour++) builder.WithAppointment(At(hour), Consultation);

        AvailabilityCalculator.FindNextAvailable(builder.Build(), ClinicA, Consultation, At(8), Now)
            .Should().Be(At(8, 0, Monday.AddDays(1)));
    }

    [Fact]
    public void FindNextAvailable_ReturnsNullWhenNothingFitsWithinTheHorizon()
    {
        var huge = new Entities.Procedure { Id = 8, Name = "Cirugía larga", DurationMinutes = 600 };

        AvailabilityCalculator.FindNextAvailable(new AgendaBuilder().Build(), ClinicA, huge, At(8), Now, horizonDays: 3)
            .Should().BeNull();
    }
}
