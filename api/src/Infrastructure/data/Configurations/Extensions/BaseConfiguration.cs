using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.data.Configurations.Extensions
{
    public static class BaseEntityConfigurationExtensions
    {
        public static void ConfigureBaseEntity<T>(this EntityTypeBuilder<T> builder) where T : BaseEntity
        {
            builder.HasKey(e => e.id);

            builder.Property(e => e.id)
                   .HasDefaultValueSql("UUID()");

            builder.Property(p => p.created_by).HasColumnType("varchar(16)");
            builder.Property(p => p.updated_by).HasColumnType("varchar(16)");
            builder.Property(p => p.updated_by).HasColumnType("varchar(16)");

            builder.Property(p => p.created_at)
                .HasColumnType("datetime")
                .HasDefaultValueSql("now()");
            builder.Property(p => p.updated_at)
                .HasColumnType("datetime")
                .HasDefaultValueSql("now()");

            builder.HasIndex(p => p.created_at);
            builder.HasIndex(p => p.updated_at);
            builder.HasIndex(p => p.deleted);
        }
    }
}