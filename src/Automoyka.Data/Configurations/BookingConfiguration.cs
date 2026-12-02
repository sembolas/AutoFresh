using Automoyka.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Automoyka.Data.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings", t =>
        {
            t.HasCheckConstraint("CK_Bookings_Status", "\"Status\" IN (1, 2, 3)");
            t.HasCheckConstraint("CK_Bookings_Time", "\"EndTime\" > \"StartTime\"");
            t.HasCheckConstraint("CK_Bookings_Price", "\"Price\" >= 0");
        });

        builder.HasKey(b => b.Id);
        builder.Property(b => b.Status).HasConversion<int>();
        builder.Property(b => b.Price).HasPrecision(10, 2);
        builder.Property(b => b.CreatedAt).HasDefaultValueSql("now()");

        builder.HasIndex(b => new { b.PostId, b.StartTime });
        builder.HasIndex(b => b.StartTime);
        builder.HasIndex(b => b.ClientId);

        builder.HasOne(b => b.Client)
            .WithMany(c => c.Bookings)
            .HasForeignKey(b => b.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Car)
            .WithMany(c => c.Bookings)
            .HasForeignKey(b => b.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Service)
            .WithMany(s => s.Bookings)
            .HasForeignKey(b => b.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Post)
            .WithMany(p => p.Bookings)
            .HasForeignKey(b => b.PostId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.CreatedBy)
            .WithMany(u => u.CreatedBookings)
            .HasForeignKey(b => b.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.CancelledBy)
            .WithMany(u => u.CancelledBookings)
            .HasForeignKey(b => b.CancelledById)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(b => b.CancelReason)
            .WithMany(r => r.Bookings)
            .HasForeignKey(b => b.CancelReasonId)
            .OnDelete(DeleteBehavior.SetNull);

        // Overlap protection for one post is enforced in the booking service inside a
        // transaction. An EXCLUDE USING gist constraint needs the btree_gist extension
        // and is added later in a raw migration.
    }
}
