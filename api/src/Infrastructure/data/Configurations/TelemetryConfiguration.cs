using Domain.Entities;
using Infrastructure.data.Configurations.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.data.Configurations;

public class TelemetryConfiguration : IEntityTypeConfiguration<Telemetry>
{
    public void Configure(EntityTypeBuilder<Telemetry> builder)
    {
        builder.ToTable("pm_tb_telemetries");

        builder.HasKey(e => e.id);

        builder.Property(e => e.id)
               .HasDefaultValueSql("UUID()");

        builder.Property(e => e.device_id).IsRequired(true);

        builder.Property(e => e.temperature).IsRequired(false);
        builder.Property(e => e.humidity).IsRequired(false);
        builder.Property(e => e.timestamp).IsRequired(true);
        
        builder.HasIndex(t => t.device_id);
    }
}
