using HotelBooking.Domain.Entities;
using HotelBooking.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Presentation.Pages
{
    [Authorize(Roles = "Admin")]
    public class AdminRoomsModel : PageModel
    {
        private readonly HotelBookingContext _context;
        public AdminRoomsModel(HotelBookingContext context) => _context = context;

        [TempData]
        public string StatusMessage { get; set; } = string.Empty;

        public List<Room> Rooms { get; set; } = new List<Room>();

        public SelectList HotelsSelectList { get; set; } = default!;

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public class InputModel
        {
            public int Id { get; set; }

            [Required(ErrorMessage = "Необхідно обрати готель")]
            [Display(Name = "Готель")]
            public int HotelId { get; set; }

            [Required(ErrorMessage = "Необхідно вказати місткість")]
            [Range(1, 10, ErrorMessage = "Місткість має бути від 1 до 10")]
            [Display(Name = "Місткість (осіб)")]
            public int Capacity { get; set; }

            [Required(ErrorMessage = "Необхідно вказати ціну за ніч")]
            [Range(1, 100000, ErrorMessage = "Ціна має бути більше 0")]
            [Display(Name = "Ціна за ніч ")]
            public int PricePerNight { get; set; }
        }

        private async Task LoadDataAsync()
        {
            Rooms = await _context.Rooms.Include(r => r.Hotel).ToListAsync();
            HotelsSelectList = new SelectList(await _context.Hotels.ToListAsync(), "Id", "Name");
        }

        public async Task OnGetAsync(int? id)
        {
            await LoadDataAsync();

            if (!id.HasValue || id.Value == 0)
            {
                Input = new InputModel();
                ModelState.Clear();
                return;
            }

            var room = await _context.Rooms.FindAsync(id.Value);
            if (room != null)
            {
                Input.Id = room.Id;
                Input.HotelId = room.HotelId;
                Input.Capacity = room.Capacity;
                Input.PricePerNight = (int)room.PricePerNight;
            }
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            await LoadDataAsync();
            if (!ModelState.IsValid)
            {
                StatusMessage = " Помилка: Перевірте введені дані";
                return Page();
            }

            var room = new Room
            {
                HotelId = Input.HotelId,
                Capacity = Input.Capacity,
                PricePerNight = Input.PricePerNight
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            StatusMessage = $" Номер успішно додано до готелю ID {Input.HotelId}";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            await LoadDataAsync();
            if (!ModelState.IsValid)
            {
                StatusMessage = " Помилка: Перевірте введені дані";
                return Page();
            }

            var room = await _context.Rooms.FindAsync(Input.Id);
            if (room == null)
            {
                StatusMessage = " Помилка: Номер не знайдено для редагування";
                return Page();
            }

            room.HotelId = Input.HotelId;
            room.Capacity = Input.Capacity;
            room.PricePerNight = Input.PricePerNight;

            _context.Rooms.Update(room);
            await _context.SaveChangesAsync();

            StatusMessage = $" Номер ID {Input.Id} успішно оновлено";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room != null)
            {
                _context.Rooms.Remove(room);
                await _context.SaveChangesAsync();
                StatusMessage = $" Номер ID {id} успішно видалено";
            }
            else
            {
                StatusMessage = " Помилка: Номер не знайдено для видалення";
            }
            return RedirectToPage();
        }
    }
}