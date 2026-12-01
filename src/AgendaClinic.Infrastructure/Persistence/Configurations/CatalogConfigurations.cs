using AgendaClinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgendaClinic.Infrastructure.Persistence.Configurations;

/// <summary>EF Core mapping of <see cref="Clinic"/>.</summary>
public sealed class ClinicConfiguration : IEntityTypeConfiguration<Clinic>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Clinic> builder)
    {
        builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Address).HasMaxLength(200);
        builder.Property(c => c.ApiKeyHash).IsRequired().HasMaxLength(64).IsFixedLength();
        builder.Property(c => c.Color).HasMaxLength(7);
        builder.HasIndex(c => c.ApiKeyHash).IsUnique();
    }
}

/// <summary>EF Core mapping of <see cref="ClinicTravelTime"/>.</summary>
public sealed class ClinicTravelTimeConfiguration : IEntityTypeConfiguration<ClinicTravelTime>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ClinicTravelTime> builder)
    {
        builder.HasKey(t => new { t.FromClinicId, t.ToClinicId });
        builder.HasOne<Clinic>().WithMany().HasForeignKey(t => t.FromClinicId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Clinic>().WithMany().HasForeignKey(t => t.ToClinicId).OnDelete(DeleteBehavior.Restrict);
    }
}

/// <summary>EF Core mapping of <see cref="Doctor"/>.</summary>
public sealed class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.Property(d => d.FullName).IsRequired().HasMaxLength(120);
        builder.Property(d => d.Specialty).HasMaxLength(80);
        builder.Property(d => d.PhotoUrl).HasMaxLength(300);
        builder.Property(d => d.IcsToken).IsRequired().HasMaxLength(64);
        builder.HasIndex(d => d.IcsToken).IsUnique();
        builder.HasMany(d => d.Schedules).WithOne().HasForeignKey(s => s.DoctorId).OnDelete(DeleteBehavior.Cascade);
    }
}

/// <summary>EF Core mapping of <see cref="DoctorClinicSchedule"/>.</summary>
public sealed class DoctorClinicScheduleConfiguration : IEntityTypeConfiguration<DoctorClinicSchedule>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<DoctorClinicSchedule> builder)
    {
        builder.Property(s => s.Start).HasColumnType("time");
        builder.Property(s => s.End).HasColumnType("time");
        builder.HasOne<Clinic>().WithMany().HasForeignKey(s => s.ClinicId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(s => new { s.DoctorId, s.DayOfWeek });
    }
}

/// <summary>EF Core mapping of <see cref="Patient"/>.</summary>
public sealed class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.Property(p => p.FullName).IsRequired().HasMaxLength(120);
        builder.Property(p => p.DocumentId).IsRequired().HasMaxLength(30);
        builder.Property(p => p.Phone).IsRequired().HasMaxLength(30);
        builder.Property(p => p.Email).HasMaxLength(120);
        builder.HasOne<Clinic>().WithMany().HasForeignKey(p => p.ClinicId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(p => new { p.ClinicId, p.DocumentId }).IsUnique();
    }
}

/// <summary>EF Core mapping of <see cref="Procedure"/>.</summary>
public sealed class ProcedureConfiguration : IEntityTypeConfiguration<Procedure>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Procedure> builder)
    {
        builder.Property(p => p.Name).IsRequired().HasMaxLength(120);
        builder.Property(p => p.Color).HasMaxLength(7);
        builder.Ignore(p => p.Duration);
        builder.Ignore(p => p.BufferAfter);
    }
}
