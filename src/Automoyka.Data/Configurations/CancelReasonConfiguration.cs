using Automoyka.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Automoyka.Data.Configurations;

public class CancelReasonConfiguration : IEntityTypeConfiguration<CancelReason>
{
    public void Configure(EntityTypeBuilder<CancelReason> builder)
    {
        builder.ToTable("CancelReasons");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Name).HasMaxLength(255).IsRequired();
        builder.HasIndex(r => r.Name).IsUnique();
    }
}
