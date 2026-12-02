using Automoyka.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Automoyka.Data.Configurations;

public class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.ToTable("Services", t =>
        {
            t.HasCheckConstraint("CK_Services_Price", "\"Price\" >= 0");
            t.HasCheckConstraint("CK_Services_Duration", "\"DurationMinutes\" > 0");
            t.HasCheckConstraint("CK_Services_Status", "\"Status\" IN (1, 2)");
        });

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Name).HasMaxLength(200).IsRequired();
        builder.Property(s => s.Price).HasPrecision(10, 2);
        builder.Property(s => s.Status).HasConversion<int>();

        builder.HasIndex(s => s.Name).IsUnique();
    }
}
