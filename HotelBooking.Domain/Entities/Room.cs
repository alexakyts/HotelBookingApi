using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Domain.Entities
{
    public class Room
    {
        public int Id { get; set; }

        [Required]
        public int HotelId { get; set; } // FK

        [Required]
        public decimal PricePerNight { get; set; }

        [Required]
        public int Capacity { get; set; }
        public Hotel Hotel { get; set; } = null!;
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}