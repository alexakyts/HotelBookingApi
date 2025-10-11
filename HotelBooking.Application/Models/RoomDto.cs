using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Application.DTOs
{
    public class RoomDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Поле обов'язкове")]
        [Display(Name = "Готель")]
        public int HotelId { get; set; }

        [Required(ErrorMessage = "Введіть ціну")]
        [Range(1, 99999, ErrorMessage = "Ціна має бути більше 0")]
        [Display(Name = "Ціна за ніч")]
        public decimal PricePerNight { get; set; }

        [Required(ErrorMessage = "Введіть місткість")]
        [Range(1, 10, ErrorMessage = "Місткість має бути від 1 до 10")]
        [Display(Name = "Місткість (осіб)")]
        public int Capacity { get; set; }
        public HotelDto? Hotel { get; set; }
    }
}