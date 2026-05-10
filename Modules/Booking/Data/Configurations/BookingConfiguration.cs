using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBookingAPI.Modules.Booking.Data.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<BookingEntity>
{
    public void Configure(EntityTypeBuilder<BookingEntity> builder)
    {
        builder.ToTable("Bookings");
        builder.HasKey(b => b.Id);

        builder.Property(b => b.TotalAmount).HasPrecision(18, 2);
        builder.Property(b => b.Status).IsRequired().HasMaxLength(20);
        builder.Property(b => b.PaymentStatus).IsRequired().HasMaxLength(20);
        builder.Property(b => b.SpecialRequests).HasMaxLength(1000);

        builder.HasOne(b => b.User)
            .WithMany(u => u.Bookings)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
