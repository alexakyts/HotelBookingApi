using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Domain.Entities
{
    public class Hotel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва готелю є обов'язковою.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Адреса є обов'язковою.")]
        public string Address { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}