using AgendaClinic.Domain.Entities;
using AgendaClinic.Domain.Enums;
using AgendaClinic.Domain.Scheduling;
using FluentAssertions;
using static AgendaClinic.Domain.Tests.AgendaBuilder;

namespace AgendaClinic.Domain.Tests;

public class DoctorAgendaTests
{
    [Fact]
    public void ItemsOfOtherDoctorsAndCancelledAppointments_AreIgnored()
    {
        var mine = new Appointment { Id = 1, DoctorId = DoctorId, Start = At(9), End = At(10) };
        var cancelled = new Appointment { Id = 2, DoctorId = DoctorId, Start = At(10), End = At(11), Status = AppointmentStatus.Cancelled };
        var otherDoctor = new Appointment { Id = 3, DoctorId = 99, Start = At(9), End = At(10) };
        var otherBlock = new ExternalBlock { DoctorId = 99, Start = At(8), End = At(9) };
        var otherSchedule = new DoctorClinicSchedule { DoctorId = 99, ClinicId = ClinicA, DayOfWeek = DayOfWeek.Monday };

        var agenda = new DoctorAgenda(DoctorId, new[] { otherSchedule }, new[] { mine, cancelled, otherDoctor }, new[] { otherBlock }, Array.Empty<ClinicTravelTime>());

        agenda.Appointments.Should().ContainSingle().Which.Should().BeSameAs(mine);
        agenda.ExternalBlocks.Should().BeEmpty();
        agenda.Schedules.Should().BeEmpty();
    }

    [Fact]
    public void DuplicatedTravelTimes_UseTheLongest()
    {
        var travel = new[]
        {
            new ClinicTravelTime { FromClinicId = 1, ToClinicId = 2, Minutes = 20 },
            new ClinicTravelTime { FromClinicId = 1, ToClinicId = 2, Minutes = 45 },
        };

        var agenda = new DoctorAgenda(DoctorId, Array.Empty<DoctorClinicSchedule>(), Array.Empty<Appointment>(), Array.Empty<ExternalBlock>(), travel);

        agenda.GetTravelMinutes(1, 2).Should().Be(45);
    }

    [Fact]
    public void AppointmentCrossingMidnight_IsOutsideWorkingHours()
    {
        var lateShift = new DoctorClinicSchedule { DoctorId = DoctorId, ClinicId = ClinicA, DayOfWeek = DayOfWeek.Monday, Start = TimeSpan.FromHours(20), End = new TimeSpan(23, 59, 59) };
        var agenda = new DoctorAgenda(DoctorId, new[] { lateShift }, Array.Empty<Appointment>(), Array.Empty<ExternalBlock>(), Array.Empty<ClinicTravelTime>());

        SchedulingPolicy.Validate(Candidate(At(23, 30), Consultation), agenda, Now)
            .Should().ContainSingle(v => v.Code == ViolationCode.OutsideWorkingHours);
    }
}
