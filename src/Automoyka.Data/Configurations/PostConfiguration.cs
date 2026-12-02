using Automoyka.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Automoyka.Data.Configurations;

public class PostConfiguration : IEntityTypeConfiguration<Post>
{
    public void Configure(EntityTypeBuilder<Post> builder)
    {
        builder.ToTable("Posts", t =>
            t.HasCheckConstraint("CK_Posts_Status", "\"Status\" IN (1, 2)"));

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).HasMaxLength(100).IsRequired();
        builder.Property(p => p.Status)
            .HasConversion<int>()
            .HasDefaultValue((int)Core.Enums.PostStatus.Active);

        builder.HasIndex(p => p.Name).IsUnique();
    }
}
