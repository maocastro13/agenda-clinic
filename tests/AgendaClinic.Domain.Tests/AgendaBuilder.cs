using AgendaClinic.Domain.Entities;
using AgendaClinic.Domain.Enums;
using AgendaClinic.Domain.Scheduling;

namespace AgendaClinic.Domain.Tests;

/// <summary>
/// Test fixture. Doctor 7 works Monday–Friday at clinic 1 (08:00–12:00) and clinic 2 (12:00–18:00).
/// Travel between clinics 1 and 2 takes 30 minutes. "Now" is Tuesday 2026-12-01 08:00.
/// </summary>
internal sealed class AgendaBuilder
{
    public const int DoctorId = 7;
    public const int ClinicA = 1;
    public const int ClinicB = 2;
    public static readonly DateTime Now = new(2026, 12, 1, 8, 0, 0);
    public static readonly DateOnly Monday = new(2026, 12, 7);

    public static readonly Procedure Consultation = new() { Id = 1, Name = "Consulta", DurationMinutes = 60, BufferAfterMinutes = 0 };
    public static readonly Procedure Botox = new() { Id = 2, Name = "Toxina", DurationMinutes = 30, BufferAfterMinutes = 15 };

    private readonly List<Appointment> _appointments = new();
    private readonly List<ExternalBlock> _blocks = new();
    private int _nextId = 100;

    public static DateTime At(int hour, int minute = 0, DateOnly? day = null) =>
        (day ?? Monday).ToDateTime(new TimeOnly(hour, minute));

    public AgendaBuilder WithAppointment(DateTime start, Procedure procedure, int clinicId = ClinicA,
        AppointmentStatus status = AppointmentStatus.Booked, int? id = null)
    {
        _appointments.Add(new Appointment
        {
            Id = id ?? _nextId++,
            DoctorId = DoctorId,
            ClinicId = clinicId,
            ProcedureId = procedure.Id,
            Start = start,
            End = start.Add(procedure.Duration),
            BufferAfterMinutes = procedure.BufferAfterMinutes,
            Status = status,
        });
        return this;
    }

    public AgendaBuilder WithExternalBlock(DateTime start, DateTime end)
    {
        _blocks.Add(new ExternalBlock { Id = _nextId++, DoctorId = DoctorId, Start = start, End = end, Source = "Clínica externa" });
        return this;
    }

    public DoctorAgenda Build()
    {
        var weekdays = new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday };
        var schedules = weekdays.SelectMany(day => new[]
        {
            new DoctorClinicSchedule { DoctorId = DoctorId, ClinicId = ClinicA, DayOfWeek = day, Start = TimeSpan.FromHours(8), End = TimeSpan.FromHours(12) },
            new DoctorClinicSchedule { DoctorId = DoctorId, ClinicId = ClinicB, DayOfWeek = day, Start = TimeSpan.FromHours(12), End = TimeSpan.FromHours(18) },
        });
        var travel = new[]
        {
            new ClinicTravelTime { FromClinicId = ClinicA, ToClinicId = ClinicB, Minutes = 30 },
            new ClinicTravelTime { FromClinicId = ClinicB, ToClinicId = ClinicA, Minutes = 30 },
        };
        return new DoctorAgenda(DoctorId, schedules, _appointments, _blocks, travel);
    }

    public static AppointmentCandidate Candidate(DateTime start, Procedure procedure, int clinicId = ClinicA, int? excludeId = null) =>
        new(DoctorId, clinicId, start, procedure, excludeId);
}
