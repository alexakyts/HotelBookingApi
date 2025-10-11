using HotelBooking.Domain.Entities;
using HotelBooking.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Presentation.Pages
{
    [Authorize(Roles = "Admin")]
    public class AdminHotelsModel : PageModel
    {
        private readonly HotelBookingContext _context;
        public AdminHotelsModel(HotelBookingContext context)
        {
            _context = context;
        }

        public List<Hotel> Hotels { get; set; } = new List<Hotel>();

        [BindProperty]
        public Hotel Input { get; set; } = new Hotel();

        [TempData]
        public string StatusMessage { get; set; } = string.Empty;

        public async Task OnGetAsync(int? id)
        {
            Hotels = await _context.Hotels.ToListAsync();

            if (id.HasValue && id.Value > 0)
            {
                var hotelToEdit = await _context.Hotels.FindAsync(id.Value);
                if (hotelToEdit != null)
                {
                    Input = hotelToEdit;
                }
            }
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            if (!ModelState.IsValid)
            {
                Hotels = await _context.Hotels.ToListAsync();
                StatusMessage = " Помилка: Перевірте правильність заповнення полів";
                return Page();
            }

            _context.Hotels.Add(Input);
            await _context.SaveChangesAsync();

            StatusMessage = $" Готель '{Input.Name}' успішнр створено";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            if (!ModelState.IsValid)
            {
                Hotels = await _context.Hotels.ToListAsync();
                StatusMessage = " Помилка: Перевірте правильність заповнення полів";
                return Page();
            }

            _context.Hotels.Update(Input);

            try
            {
                await _context.SaveChangesAsync();
                StatusMessage = $" Готель #{Input.Id} успішно оновлено";
            }
            catch (DbUpdateConcurrencyException)
            {
                StatusMessage = " Помилка оновлення: Конфлікт доступу до даних";
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var hotel = await _context.Hotels.FindAsync(id);
            if (hotel == null)
            {
                StatusMessage = $" Помилка: Готель #{id} не знайдено";
                return RedirectToPage();
            }

            _context.Hotels.Remove(hotel);
            await _context.SaveChangesAsync();

            StatusMessage = $" Готель #{id} успішно видалено";
            return RedirectToPage();
        }
    }
}