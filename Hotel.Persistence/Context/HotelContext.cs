using Hotel.Domain.Entities;
using Hotel.Persistence.Configrations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Persistence.Context
{
    public class HotelContext : DbContext
    {
        public HotelContext(DbContextOptions<HotelContext> options) : base (options)
        { 
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookingConfigration).Assembly);
            base.OnModelCreating(modelBuilder);
           
        }

        DbSet<Booking> bookings { get; set; }
        DbSet<Guest> guest { get; set; }
        DbSet<Payment> payment { get; set; }
        DbSet<Room> room { get; set; } 
    }
}
