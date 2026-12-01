using AgendaClinic.Domain.Enums;
using AgendaClinic.Domain.Scheduling;
using FluentAssertions;
using static AgendaClinic.Domain.Tests.AgendaBuilder;

namespace AgendaClinic.Domain.Tests;

public class SchedulingPolicyTests
{
    private static IReadOnlyList<SchedulingViolation> Validate(AgendaBuilder builder, AppointmentCandidate candidate) =>
        SchedulingPolicy.Validate(candidate, builder.Build(), Now);

    [Fact]
    public void FreeSlotWithinWorkingHours_IsValid()
    {
        Validate(new AgendaBuilder(), Candidate(At(9), Consultation)).Should().BeEmpty();
    }

    // ---------- 1. Interval overlap ----------

    [Fact]
    public void NineToTen_Versus_NineThirtyToTenThirty_IsOverlap()
    {
        var agenda = new AgendaBuilder().WithAppointment(At(9), Consultation);

        var violations = Validate(agenda, Candidate(At(9, 30), Consultation));

        violations.Should().ContainSingle(v => v.Code == ViolationCode.Overlap);
        violations[0].Conflict.Should().Be(new TimeRange(At(9), At(10)));
    }

    [Fact]
    public void CandidateEndingInsideExisting_IsOverlap()
    {
        var agenda = new AgendaBuilder().WithAppointment(At(10), Consultation);

        Validate(agenda, Candidate(At(9, 30), Consultation))
            .Should().Contain(v => v.Code == ViolationCode.Overlap);
    }

    [Fact]
    public void AdjacentAppointmentWithoutBuffer_IsValid()
    {
        var agenda = new AgendaBuilder().WithAppointment(At(9), Consultation);

        Validate(agenda, Candidate(At(10), Consultation)).Should().BeEmpty();
    }

    [Fact]
    public void CancelledAppointment_DoesNotBlock()
    {
        var agenda = new AgendaBuilder().WithAppointment(At(9), Consultation, status: AppointmentStatus.Cancelled);

        Validate(agenda, Candidate(At(9), Consultation)).Should().BeEmpty();
    }

    [Fact]
    public void MovingAnAppointment_IgnoresItsOwnCurrentSlot()
    {
        var agenda = new AgendaBuilder().WithAppointment(At(9), Consultation, id: 42);

        Validate(agenda, Candidate(At(9, 30), Consultation, excludeId: 42)).Should().BeEmpty();
    }

    // ---------- 2. Buffers ----------

    [Fact]
    public void ExistingBuffer_BlocksTheNextQuarterHour()
    {
        // Botox 9:00–9:30 + 15 min buffer → doctor busy until 9:45.
        var agenda = new AgendaBuilder().WithAppointment(At(9), Botox);

        Validate(agenda, Candidate(At(9, 30), Consultation))
            .Should().ContainSingle(v => v.Code == ViolationCode.Overlap);
    }

    [Fact]
    public void StartingRightAfterExistingBuffer_IsValid()
    {
        var agenda = new AgendaBuilder().WithAppointment(At(9), Botox);

        Validate(agenda, Candidate(At(9, 45), Consultation)).Should().BeEmpty();
    }

    [Fact]
    public void CandidateBuffer_CannotOverlapTheNextAppointment()
    {
        // Candidate Botox 9:30–10:00 + 15 min buffer → busy until 10:15, but 10:00 is taken.
        var agenda = new AgendaBuilder().WithAppointment(At(10), Consultation);

        Validate(agenda, Candidate(At(9, 30), Botox))
            .Should().ContainSingle(v => v.Code == ViolationCode.Overlap);
    }

    // ---------- 3. Travel time between clinics ----------

    [Fact]
    public void NextClinicWithoutTravelTime_IsTravelViolation()
    {
        // Clinic A until 12:00; clinic B at 12:00 leaves no time for the 30-minute trip.
        var agenda = new AgendaBuilder().WithAppointment(At(11), Consultation, ClinicA);

        Validate(agenda, Candidate(At(12), Consultation, ClinicB))
            .Should().ContainSingle(v => v.Code == ViolationCode.TravelTime);
    }

    [Fact]
    public void NextClinicWithEnoughTravelTime_IsValid()
    {
        var agenda = new AgendaBuilder().WithAppointment(At(11), Consultation, ClinicA);

        Validate(agenda, Candidate(At(12, 30), Consultation, ClinicB)).Should().BeEmpty();
    }

    [Fact]
    public void PreviousClinicTravelTime_AlsoAppliesBeforeAFollowingAppointment()
    {
        // Candidate at A 11:00–12:00 + 30 min trip = 12:30, but B already starts at 12:15.
        var agenda = new AgendaBuilder().WithAppointment(At(12, 15), Consultation, ClinicB);

        Validate(agenda, Candidate(At(11), Consultation, ClinicA))
            .Should().ContainSingle(v => v.Code == ViolationCode.TravelTime);
    }

    [Fact]
    public void TravelTimeStartsAfterTheBuffer()
    {
        // Botox at A 11:00–11:30 + 15 buffer = 11:45, + 30 trip = 12:15.
        var agenda = new AgendaBuilder().WithAppointment(At(11), Botox, ClinicA);

        Validate(agenda, Candidate(At(12), Consultation, ClinicB))
            .Should().ContainSingle(v => v.Code == ViolationCode.TravelTime);
        Validate(agenda, Candidate(At(12, 15), Consultation, ClinicB)).Should().BeEmpty();
    }

    [Fact]
    public void SameClinic_RequiresNoTravelTime()
    {
        var agenda = new AgendaBuilder().WithAppointment(At(12), Consultation, ClinicB);

        Validate(agenda, Candidate(At(13), Consultation, ClinicB)).Should().BeEmpty();
    }

    [Fact]
    public void UnknownTravelTime_DefaultsToZero()
    {
        var agenda = new AgendaBuilder().Build();

        agenda.GetTravelMinutes(AgendaBuilder.ClinicA, 99).Should().Be(0);
        agenda.GetTravelMinutes(AgendaBuilder.ClinicA, AgendaBuilder.ClinicA).Should().Be(0);
        agenda.GetTravelMinutes(AgendaBuilder.ClinicA, AgendaBuilder.ClinicB).Should().Be(30);
    }

    // ---------- 5. Working hours, past dates and external blocks ----------

    [Theory]
    [InlineData(7, 30)]   // starts before the shift
    [InlineData(11, 30)]  // ends at 12:30, after the shift
    public void OutsideWorkingHours_IsRejected(int hour, int minute)
    {
        Validate(new AgendaBuilder(), Candidate(At(hour, minute), Consultation))
            .Should().ContainSingle(v => v.Code == ViolationCode.OutsideWorkingHours);
    }

    [Fact]
    public void EndingExactlyAtShiftEnd_IsValid()
    {
        Validate(new AgendaBuilder(), Candidate(At(11), Consultation)).Should().BeEmpty();
    }

    [Fact]
    public void WrongClinicForThatShift_IsOutsideWorkingHours()
    {
        // In the morning the doctor works at clinic A, not B.
        Validate(new AgendaBuilder(), Candidate(At(9), Consultation, ClinicB))
            .Should().ContainSingle(v => v.Code == ViolationCode.OutsideWorkingHours);
    }

    [Fact]
    public void DayWithoutSchedule_IsOutsideWorkingHours()
    {
        var sunday = new DateOnly(2026, 12, 6);

        Validate(new AgendaBuilder(), Candidate(At(9, 0, sunday), Consultation))
            .Should().ContainSingle(v => v.Code == ViolationCode.OutsideWorkingHours);
    }

    [Fact]
    public void PastDate_IsRejected()
    {
        var yesterday = new DateOnly(2026, 11, 30); // Monday, within working hours.

        Validate(new AgendaBuilder(), Candidate(At(9, 0, yesterday), Consultation))
            .Should().Contain(v => v.Code == ViolationCode.PastDate);
    }

    [Fact]
    public void ExternalBlock_IsRejected()
    {
        var agenda = new AgendaBuilder().WithExternalBlock(At(9), At(10));

        Validate(agenda, Candidate(At(9, 30), Consultation))
            .Should().ContainSingle(v => v.Code == ViolationCode.ExternalBlock);
    }

    [Fact]
    public void ProcedureWithoutDuration_IsInvalidRange()
    {
        var zero = new Entities.Procedure { Id = 9, Name = "Nada", DurationMinutes = 0 };

        Validate(new AgendaBuilder(), Candidate(At(9), zero))
            .Should().ContainSingle(v => v.Code == ViolationCode.InvalidRange);
    }

    [Fact]
    public void Violations_HaveSpanishMessages()
    {
        var agenda = new AgendaBuilder().WithAppointment(At(9), Consultation);

        var violation = Validate(agenda, Candidate(At(9, 30), Consultation)).Single();

        violation.Message.Should().Be("El médico ya tiene una cita de 09:00 a 10:00.");
    }

    [Fact]
    public void MultipleProblems_AreAllReported()
    {
        var agenda = new AgendaBuilder().WithAppointment(At(11), Consultation).WithExternalBlock(At(11), At(12));

        Validate(agenda, Candidate(At(11, 30), Consultation)).Select(v => v.Code)
            .Should().BeEquivalentTo(new[] { ViolationCode.OutsideWorkingHours, ViolationCode.Overlap, ViolationCode.ExternalBlock });
    }
}
