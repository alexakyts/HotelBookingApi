using Microsoft.AspNetCore.Identity;

namespace HotelBooking.Domain.Entities
{
    public class User : IdentityUser
    {
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}