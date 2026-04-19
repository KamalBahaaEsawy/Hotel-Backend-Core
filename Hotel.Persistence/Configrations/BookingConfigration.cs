using Hotel.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Persistence.Configrations
{
    public class BookingConfigration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.HasKey(p=>p.Id);
            builder.HasOne(p => p.Payment)
                .WithOne(p=>p.Booking)
                .HasForeignKey<Booking>(b=>b.PaymentId)
                .OnDelete(DeleteBehavior.SetNull);
            builder.HasOne(b=>b.Room)
                .WithMany(p=>p.Bookings)
                .HasForeignKey(b=>b.RoomId)
                .OnDelete(DeleteBehavior.SetNull);
            builder.HasOne(p=>p.guest)
                .WithMany(p=>p.Bookings)
                .HasForeignKey(p=>p.GustId)
                .OnDelete(DeleteBehavior.SetNull);
            builder.Property(p=>p.TotalPrice).HasPrecision(0,0).HasDefaultValue(0.0);

        }
    }
}
