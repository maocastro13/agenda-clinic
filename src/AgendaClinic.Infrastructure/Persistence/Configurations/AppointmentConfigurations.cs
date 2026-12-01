using AgendaClinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgendaClinic.Infrastructure.Persistence.Configurations;

/// <summary>EF Core mapping of <see cref="Appointment"/>.</summary>
public sealed class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.Property(a => a.Start).HasColumnType("datetime2(0)");
        builder.Property(a => a.End).HasColumnType("datetime2(0)");
        builder.Property(a => a.Notes).HasMaxLength(500);
        builder.Property(a => a.RowVersion).IsRowVersion();
        builder.Ignore(a => a.OccupiedEnd);
        builder.Ignore(a => a.IsActive);

        builder.HasOne(a => a.Doctor).WithMany().HasForeignKey(a => a.DoctorId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(a => a.Clinic).WithMany().HasForeignKey(a => a.ClinicId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(a => a.Patient).WithMany().HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(a => a.Procedure).WithMany().HasForeignKey(a => a.ProcedureId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(a => a.Services).WithOne().HasForeignKey(s => s.AppointmentId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(a => new { a.DoctorId, a.Start });
        builder.HasIndex(a => new { a.ClinicId, a.Start });
    }
}

/// <summary>EF Core mapping of <see cref="AppointmentService"/>.</summary>
public sealed class AppointmentServiceConfiguration : IEntityTypeConfiguration<AppointmentService>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<AppointmentService> builder)
    {
        builder.Property(s => s.Name).IsRequired().HasMaxLength(80);
    }
}

/// <summary>EF Core mapping of <see cref="ExternalBlock"/>.</summary>
public sealed class ExternalBlockConfiguration : IEntityTypeConfiguration<ExternalBlock>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ExternalBlock> builder)
    {
        builder.Property(b => b.Start).HasColumnType("datetime2(0)");
        builder.Property(b => b.End).HasColumnType("datetime2(0)");
        builder.Property(b => b.Source).IsRequired().HasMaxLength(200);
        builder.Property(b => b.ExternalUid).HasMaxLength(255);
        builder.HasOne<Doctor>().WithMany().HasForeignKey(b => b.DoctorId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(b => new { b.DoctorId, b.Start });
        builder.HasIndex(b => new { b.DoctorId, b.ExternalUid }).IsUnique().HasFilter("[ExternalUid] IS NOT NULL");
    }
}

/// <summary>EF Core mapping of <see cref="ExternalCalendarLink"/>.</summary>
public sealed class ExternalCalendarLinkConfiguration : IEntityTypeConfiguration<ExternalCalendarLink>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ExternalCalendarLink> builder)
    {
        builder.Property(l => l.ExternalClinicName).IsRequired().HasMaxLength(120);
        builder.Property(l => l.IcsUrl).HasMaxLength(500);
        builder.HasOne<Doctor>().WithMany().HasForeignKey(l => l.DoctorId).OnDelete(DeleteBehavior.Cascade);
    }
}

/// <summary>EF Core mapping of <see cref="ReplicationTask"/>.</summary>
public sealed class ReplicationTaskConfiguration : IEntityTypeConfiguration<ReplicationTask>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ReplicationTask> builder)
    {
        builder.Property(t => t.TargetExternalClinic).IsRequired().HasMaxLength(120);
        builder.Property(t => t.Payload).IsRequired().HasMaxLength(1000);
        builder.Property(t => t.CreatedAt).HasColumnType("datetime2(0)");
        builder.Property(t => t.DoneAt).HasColumnType("datetime2(0)");
        builder.HasOne<Appointment>().WithMany().HasForeignKey(t => t.AppointmentId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(t => new { t.Done, t.CreatedAt });
    }
}
