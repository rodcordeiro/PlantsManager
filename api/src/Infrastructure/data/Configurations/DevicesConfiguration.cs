using Domain.Entities;
using Infrastructure.data.Configurations.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.data.Configurations;

public class DeviceConfiguration : IEntityTypeConfiguration<Device>
{
    public void Configure(EntityTypeBuilder<Device> builder)
    {
        builder.ToTable("pm_tb_devices");

        builder.Property(e => e.device_id)
               .IsRequired()
               .HasMaxLength(150);

        builder.ConfigureBaseEntity();
    }
}
