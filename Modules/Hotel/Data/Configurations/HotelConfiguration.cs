using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBookingAPI.Modules.Hotel.Data.Configurations;

public class HotelConfiguration : IEntityTypeConfiguration<HotelEntity>
{
    public void Configure(EntityTypeBuilder<HotelEntity> builder)
    {
        builder.ToTable("Hotels");
        builder.HasKey(h => h.Id);

        builder.Property(h => h.Name).IsRequired().HasMaxLength(200);
        builder.Property(h => h.Email).HasMaxLength(200);
        builder.Property(h => h.PhoneNumber).HasMaxLength(20);
        builder.Property(h => h.City).HasMaxLength(100);
        builder.Property(h => h.State).HasMaxLength(100);
        builder.Property(h => h.PinCode).HasMaxLength(10);

        builder.HasMany(h => h.Rooms)
            .WithOne(r => r.Hotel)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(h => h.Reviews)
            .WithOne(r => r.Hotel)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
