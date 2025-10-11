using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Application.DTOs
{
    public class HotelDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва є обов'язковою.")]
        [StringLength(100, ErrorMessage = "Максимум 100 символів.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Адреса є обов'язковою.")]
        [StringLength(200, ErrorMessage = "Максимум 200 символів.")]
        public string Address { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Максимум 500 символів.")]
        public string? Description { get; set; }
    }
}