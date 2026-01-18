using Domain.Entities;
using Infrastructure.data.Configurations.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.data.Configurations;

public class PlantConfiguration : IEntityTypeConfiguration<Plant>
{
    public void Configure(EntityTypeBuilder<Plant> builder)
    {
        builder.ToTable("pm_tb_plants");

        builder.Property(e => e.name)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(e => e.scientific_name);
        
        builder.Property(e => e.solar_light)
            .HasConversion<string>();

        builder.Property(e => e.humidity_percent);

        builder.Property(e => e.last_fertilization);
        
        builder.HasIndex(t => t.id);
        builder.HasIndex(t => t.last_fertilization);

        builder.ConfigureBaseEntity();
    }
}
