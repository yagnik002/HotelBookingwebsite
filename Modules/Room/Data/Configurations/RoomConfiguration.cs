using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBookingAPI.Modules.Room.Data.Configurations;

public class RoomConfiguration : IEntityTypeConfiguration<RoomEntity>
{
    public void Configure(EntityTypeBuilder<RoomEntity> builder)
    {
        builder.ToTable("Rooms");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.RoomNumber).IsRequired().HasMaxLength(20);
        builder.Property(r => r.RoomType).IsRequired().HasMaxLength(50);
        builder.Property(r => r.PricePerNight).HasPrecision(18, 2);
        builder.Property(r => r.Amenities).HasMaxLength(1000);
    }
}
