using HotelBooking.Domain.Entities; // Потрібен для доступу до вашого класу User
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure
{
    public class HotelBookingContext(DbContextOptions<HotelBookingContext> options)
        : IdentityDbContext<User, IdentityRole, string>(options)
    {
        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Booking> Bookings { get; set; }
    }
}